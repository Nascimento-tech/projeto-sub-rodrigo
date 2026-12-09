using Microsoft.AspNetCore.Mvc;
using Reunioes.Modelos;
using Reunioes.Negocio;

namespace Reunioes.Controllers
{
    [ApiController]
    [Route("api/reservas")]
    public class ReservaController : ControllerBase
    {
        private ReservaService servico;

        public ReservaController(ReservaService servico)
        {
            this.servico = servico;
        }

        [HttpPost]
        public IActionResult Cadastrar([FromBody] Reserva reserva)
        {
            ErroOperacao resultado = servico.Cadastrar(reserva, out string mensagem);

            if (resultado != ErroOperacao.Sucesso)
            {
                return MapearErro(resultado, mensagem);
            }

            return CreatedAtAction(nameof(Consultar), new { id = reserva.Id }, reserva);
        }

        [HttpGet("{id:guid}")]
        public IActionResult Consultar(Guid id)
        {
            Reserva? reserva = servico.Consultar(id);

            if (reserva == null)
            {
                return NotFound("A reserva não foi encontrada.");
            }

            return Ok(reserva);
        }

        [HttpPut("{id:guid}")]
        public IActionResult Reagendar(Guid id, [FromBody] Reserva dados)
        {
            ErroOperacao resultado = servico.Reagendar(id, dados, out string mensagem);

            if (resultado != ErroOperacao.Sucesso)
            {
                return MapearErro(resultado, mensagem);
            }

            return Ok(servico.Consultar(id));
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Cancelar(Guid id)
        {
            ErroOperacao resultado = servico.Cancelar(id, out string mensagem);

            if (resultado != ErroOperacao.Sucesso)
            {
                return MapearErro(resultado, mensagem);
            }

            return NoContent();
        }

        [HttpGet("ultimos-7-dias")]
        public IActionResult ContarUltimosSeteDias()
        {
            int total = servico.ContarUltimosSeteDias();
            DateTime fim = DateTime.Now;
            DateTime inicio = fim.AddDays(-7);

            return Ok(new
            {
                dataInicio = inicio,
                dataFim = fim,
                totalReservas = total
            });
        }

        private IActionResult MapearErro(ErroOperacao erro, string mensagem)
        {
            if (erro == ErroOperacao.DadosInvalidos)
            {
                return BadRequest(mensagem);
            }

            if (erro == ErroOperacao.NaoEncontrado)
            {
                return NotFound(mensagem);
            }

            if (erro == ErroOperacao.Conflito)
            {
                return Conflict(mensagem);
            }

            return StatusCode(500, "Ocorreu um erro inesperado.");
        }
    }
}
