using Reunioes.Contextos;
using Reunioes.Modelos;

namespace Reunioes.Negocio
{
    public enum ErroOperacao
    {
        Sucesso,
        DadosInvalidos,
        NaoEncontrado,
        Conflito
    }

    public class SalaService
    {
        private ReunioesDbContext contexto;

        public SalaService(ReunioesDbContext contexto)
        {
            this.contexto = contexto;
        }

        public List<Sala> Listar(string? nome, int pagina)
        {
            int itensPorPagina = 10;
            int pular = (pagina - 1) * itensPorPagina;

            if (!string.IsNullOrWhiteSpace(nome))
            {
                return contexto.Salas
                    .Where(sala => sala.Nome.Contains(nome.Trim()))
                    .OrderBy(sala => sala.Andar)
                    .ThenBy(sala => sala.Nome)
                    .Skip(pular)
                    .Take(itensPorPagina)
                    .ToList();
            }

            return contexto.Salas
                .OrderBy(sala => sala.Andar)
                .ThenBy(sala => sala.Nome)
                .Skip(pular)
                .Take(itensPorPagina)
                .ToList();
        }

        public Sala? Consultar(Guid id)
        {
            return contexto.Salas.FirstOrDefault(sala => sala.Id == id);
        }

        public ErroOperacao Cadastrar(Sala sala, out string mensagem)
        {
            if (!Validar(sala, out mensagem))
            {
                return ErroOperacao.DadosInvalidos;
            }
            sala.Nome = sala.Nome.Trim();

            contexto.Salas.Add(sala);
            contexto.SaveChanges();

            mensagem = string.Empty;
            return ErroOperacao.Sucesso;
        }

        public ErroOperacao Atualizar(Guid id, Sala dados, out string mensagem)
        {
            Sala? sala = Consultar(id);

            if (sala == null)
            {
                mensagem = "A sala não foi encontrada.";
                return ErroOperacao.NaoEncontrado;
            }

            if (!Validar(dados, out mensagem))
            {
                return ErroOperacao.DadosInvalidos;
            }

            sala.Nome = dados.Nome.Trim();
            sala.Andar = dados.Andar;
            sala.QuantidadeAssentos = dados.QuantidadeAssentos;

            contexto.SaveChanges();

            mensagem = string.Empty;
            return ErroOperacao.Sucesso;
        }

        public ErroOperacao Excluir(Guid id, out string mensagem)
        {
            Sala? sala = Consultar(id);

            if (sala == null)
            {
                mensagem = "A sala não foi encontrada.";
                return ErroOperacao.NaoEncontrado;
            }

            bool temReservas = contexto.Reservas.Any(reserva => reserva.SalaId == id);

            if (temReservas)
            {
                mensagem = "Não é possível excluir uma sala que possui reservas.";
                return ErroOperacao.Conflito;
            }

            contexto.Salas.Remove(sala);
            contexto.SaveChanges();

            mensagem = string.Empty;
            return ErroOperacao.Sucesso;
        }

        public ErroOperacao CalcularHorasLivres(
            DateTime? dataInicio,
            DateTime? dataFim,
            out List<Sala> salas,
            out string mensagem)
        {
            salas = new List<Sala>();

            if (!dataInicio.HasValue || !dataFim.HasValue)
            {
                mensagem = "Informe a data inicial e a data final.";
                return ErroOperacao.DadosInvalidos;
            }

            DateTime primeiroDia = dataInicio.Value.Date;
            DateTime ultimoDia = dataFim.Value.Date;

            if (ultimoDia < primeiroDia)
            {
                mensagem = "A data final não pode ser anterior à inicial.";
                return ErroOperacao.DadosInvalidos;
            }

            salas = contexto.Salas
                .OrderBy(sala => sala.Andar)
                .ThenBy(sala => sala.Nome)
                .ToList();

            foreach (Sala sala in salas)
            {
                decimal minutosLivres = 0;

                for (DateTime dia = primeiroDia; dia <= ultimoDia; dia = dia.AddDays(1))
                {
                    DateTime abertura = dia.AddHours(8);
                    DateTime fechamento = dia.AddHours(19);

                    List<Reserva> reservasDoDia = contexto.Reservas
                        .Where(reserva =>
                            reserva.SalaId == sala.Id && !reserva.Cancelada &&
                            reserva.HorarioInicio.HasValue &&
                            reserva.HorarioFim.HasValue &&
                            reserva.HorarioInicio.Value < fechamento &&
                            reserva.HorarioFim.Value > abertura)
                        .OrderBy(reserva => reserva.HorarioInicio)
                        .ToList();

                    DateTime horarioAtual = abertura;

                    foreach (Reserva reserva in reservasDoDia)
                    {
                        DateTime inicioReserva = reserva.HorarioInicio.GetValueOrDefault();
                        DateTime fimReserva = reserva.HorarioFim.GetValueOrDefault();
                        DateTime inicioOcupado = inicioReserva < abertura ? abertura : inicioReserva;
                        DateTime fimOcupado = fimReserva > fechamento ? fechamento : fimReserva;

                        if (inicioOcupado > horarioAtual)
                        {
                            minutosLivres += (decimal)(inicioOcupado - horarioAtual).TotalMinutes;
                        }

                        if (fimOcupado > horarioAtual)
                        {
                            horarioAtual = fimOcupado;
                        }
                    }

                    if (horarioAtual < fechamento)
                    {
                        minutosLivres += (decimal)(fechamento - horarioAtual).TotalMinutes;
                    }
                }

                sala.HorasLivres = Math.Round(minutosLivres / 60, 2);
            }

            mensagem = string.Empty;
            return ErroOperacao.Sucesso;
        }

        private bool Validar(Sala sala, out string mensagem)
        {
            if (string.IsNullOrWhiteSpace(sala.Nome))
            {
                mensagem = "O nome da sala não pode ficar vazio.";
                return false;
            }

            if (sala.Nome.Length > 120)
            {
                mensagem = "O nome deve ter no máximo 120 caracteres.";
                return false;
            }

            if (!sala.Andar.HasValue)
            {
                mensagem = "O andar é obrigatório.";
                return false;
            }

            if (sala.Andar.Value < 0)
            {
                mensagem = "O andar não pode ser negativo.";
                return false;
            }

            if (!sala.QuantidadeAssentos.HasValue || sala.QuantidadeAssentos.Value < 1)
            {
                mensagem = "A sala precisa ter pelo menos um assento.";
                return false;
            }

            mensagem = string.Empty;
            return true;
        }
    }
}


