using Microsoft.AspNetCore.Mvc;
using Reunioes.Modelos;
using Reunioes.Negocio;

namespace Reunioes.Controllers
{
    [ApiController]
    [Route("api/salas")]
    public class SalaController : ControllerBase
    {
        private SalaService servico;

        public SalaController(SalaService servico)
        {
            this.servico = servico;
        }

        [HttpGet]
        public IActionResult Listar(int pagina = 1, string? nome = null)
        {
            if (pagina < 1)
            {
                return BadRequest("A página deve ser maior ou igual a 1.");
            }

            return Ok(servico.Listar(nome, pagina));
        }

        [HttpGet("{id:guid}")]
        public IActionResult Consultar(Guid id)
        {
            Sala? sala = servico.Consultar(id);

            if (sala == null)
            {
                return NotFound("A sala não foi encontrada.");
            }

            return Ok(sala);
        }

        [HttpPost]
        public IActionResult Cadastrar([FromBody] Sala sala)
        {
            ErroOperacao resultado = servico.Cadastrar(sala, out string mensagem);

            if (resultado != ErroOperacao.Sucesso)
            {
                return MapearErro(resultado, mensagem);
            }

            return CreatedAtAction(nameof(Consultar), new { id = sala.Id }, sala);
        }

        [HttpPut("{id:guid}")]
        public IActionResult Atualizar(Guid id, [FromBody] Sala dados)
        {
            ErroOperacao resultado = servico.Atualizar(id, dados, out string mensagem);

            if (resultado != ErroOperacao.Sucesso)
            {
                return MapearErro(resultado, mensagem);
            }

            return Ok(servico.Consultar(id));
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Excluir(Guid id)
        {
            ErroOperacao resultado = servico.Excluir(id, out string mensagem);

            if (resultado != ErroOperacao.Sucesso)
            {
                return MapearErro(resultado, mensagem);
            }

            return NoContent();
        }

        [HttpGet("disponibilidade")]
        public IActionResult CalcularHorasLivres(DateTime? dataInicio, DateTime? dataFim)
        {
            ErroOperacao resultado = servico.CalcularHorasLivres(
                dataInicio,
                dataFim,
                out List<Sala> salas,
                out string mensagem);

            if (resultado != ErroOperacao.Sucesso)
            {
                return MapearErro(resultado, mensagem);
            }

            return Ok(salas);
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
