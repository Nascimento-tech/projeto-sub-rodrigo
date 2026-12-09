using Microsoft.EntityFrameworkCore;
using Reunioes.Contextos;
using Reunioes.Modelos;

namespace Reunioes.Negocio
{
    public class ReservaService
    {
        private ReunioesDbContext contexto;

        public ReservaService(ReunioesDbContext contexto)
        {
            this.contexto = contexto;
        }

        public Reserva? Consultar(Guid id)
        {
            return contexto.Reservas.FirstOrDefault(reserva => reserva.Id == id);
        }

        public ErroOperacao Cadastrar(Reserva reserva, out string mensagem)
        {
            ErroOperacao validacao = ValidarHorario(reserva, out mensagem);

            if (validacao != ErroOperacao.Sucesso)
            {
                return validacao;
            }

            Guid salaId = reserva.SalaId.GetValueOrDefault();
            bool salaExiste = contexto.Salas.Any(sala => sala.Id == salaId);

            if (!salaExiste)
            {
                mensagem = "A sala informada não foi encontrada.";
                return ErroOperacao.NaoEncontrado;
            }

            if (TemConflito(
                salaId,
                reserva.HorarioInicio.GetValueOrDefault(),
                reserva.HorarioFim.GetValueOrDefault(),
                null))
            {
                mensagem = "Já existe uma reserva sobreposta para essa sala.";
                return ErroOperacao.Conflito;
            }
            contexto.Reservas.Add(reserva);
            contexto.SaveChanges();

            mensagem = string.Empty;
            return ErroOperacao.Sucesso;
        }

        public ErroOperacao Reagendar(Guid id, Reserva dados, out string mensagem)
        {
            Reserva? reserva = Consultar(id);

            if (reserva == null)
            {
                mensagem = "A reserva não foi encontrada.";
                return ErroOperacao.NaoEncontrado;
            }

            if (reserva.Cancelada)
            {
                mensagem = "Uma reserva cancelada não pode ser reagendada.";
                return ErroOperacao.DadosInvalidos;
            }

            if (!reserva.HorarioInicio.HasValue ||
                reserva.HorarioInicio.Value <= DateTime.Now)
            {
                mensagem = "Só é possível reagendar reservas que ainda não começaram.";
                return ErroOperacao.DadosInvalidos;
            }

            ErroOperacao validacao = ValidarHorario(dados, out mensagem);

            if (validacao != ErroOperacao.Sucesso)
            {
                return validacao;
            }

            Guid salaId = reserva.SalaId.GetValueOrDefault();

            if (TemConflito(
                salaId,
                dados.HorarioInicio.GetValueOrDefault(),
                dados.HorarioFim.GetValueOrDefault(),
                reserva.Id))
            {
                mensagem = "O novo horário conflita com outra reserva desta sala.";
                return ErroOperacao.Conflito;
            }

            reserva.HorarioInicio = dados.HorarioInicio;
            reserva.HorarioFim = dados.HorarioFim;
            contexto.SaveChanges();

            mensagem = string.Empty;
            return ErroOperacao.Sucesso;
        }
        public ErroOperacao Cancelar(Guid id, out string mensagem)
        {
            Reserva? reserva = Consultar(id);

            if (reserva == null)
            {
                mensagem = "A reserva não foi encontrada.";
                return ErroOperacao.NaoEncontrado;
            }

            if (reserva.Cancelada)
            {
                mensagem = "A reserva já está cancelada.";
                return ErroOperacao.Conflito;
            }

            reserva.MarcarComoCancelada();
            contexto.SaveChanges();

            mensagem = string.Empty;
            return ErroOperacao.Sucesso;
        }

        public int ContarUltimosSeteDias()
        {
            DateTime agora = DateTime.Now;
            DateTime seteDiasAtras = agora.AddDays(-7);

            return contexto.Reservas.Count(reserva =>
                !reserva.Cancelada &&
                reserva.CriadaEm >= seteDiasAtras &&
                reserva.CriadaEm <= agora);
        }

        private ErroOperacao ValidarHorario(Reserva reserva, out string mensagem)
        {
            if (!reserva.SalaId.HasValue || reserva.SalaId.Value == Guid.Empty)
            {
                mensagem = "Informe uma sala válida.";
                return ErroOperacao.DadosInvalidos;
            }

            if (!reserva.HorarioInicio.HasValue || !reserva.HorarioFim.HasValue)
            {
                mensagem = "Informe o horário de início e de fim.";
                return ErroOperacao.DadosInvalidos;
            }

            DateTime inicio = reserva.HorarioInicio.Value;
            DateTime fim = reserva.HorarioFim.Value;

            if (inicio <= DateTime.Now)
            {
                mensagem = "A reserva precisa começar em uma data e horário futuros.";
                return ErroOperacao.DadosInvalidos;
            }

            if (fim <= inicio)
            {
                mensagem = "O fim deve ser posterior ao início.";
                return ErroOperacao.DadosInvalidos;
            }

            if (inicio.Date != fim.Date)
            {
                mensagem = "A reserva deve começar e terminar no mesmo dia.";
                return ErroOperacao.DadosInvalidos;
            }

            if (inicio.TimeOfDay < new TimeSpan(8, 0, 0) ||
                fim.TimeOfDay > new TimeSpan(19, 0, 0))
            {
                mensagem = "A reserva deve ocorrer entre 08:00 e 19:00.";
                return ErroOperacao.DadosInvalidos;
            }

            mensagem = string.Empty;
            return ErroOperacao.Sucesso;
        }

        private bool TemConflito(Guid salaId, DateTime inicio, DateTime fim, Guid? ignorarId)
        {
            var reservas = contexto.Reservas
                .Where(reserva => reserva.SalaId == salaId && !reserva.Cancelada);

            if (ignorarId.HasValue)
            {
                reservas = reservas.Where(reserva => reserva.Id != ignorarId.Value);
            }

            return reservas.Any(reserva =>
                reserva.HorarioInicio.HasValue &&
                reserva.HorarioFim.HasValue &&
                reserva.HorarioInicio.Value < fim &&
                reserva.HorarioFim.Value > inicio);
        }
    }
}







