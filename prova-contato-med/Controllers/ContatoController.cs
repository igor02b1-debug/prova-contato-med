using Microsoft.AspNetCore.Mvc;
using Prova_contato_business.DTO;
using Prova_contato_business.Services.Interface;
using Prova_contato_business.Exeption;

namespace prova_contato_med.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContatosController : ControllerBase
    {
        private readonly IContatoService _service;

        public ContatosController(IContatoService service)
        {
            _service = service;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ContatoDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Criar([FromBody] RegistrarContatoDto dto)
        {
            try
            {
                var contato = await _service.CriarAsync(dto);
                return CreatedAtAction(nameof(ObterAtivoPorId), new { id = contato.Id }, contato);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ContatoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Atualizar(int id, [FromBody] RegistrarContatoDto dto)
        {
            try
            {
                var contato = await _service.AtualizarAsync(id, dto);
                return Ok(contato);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }

            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                await _service.ExcluirAsync(id);
                return NoContent();
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }


        [HttpGet("ativos")]
        [ProducesResponseType(typeof(List<ContatoDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ListarAtivos()
        {
            try
            {
                var contatos = await _service.ListarAtivosAsync();
                return Ok(contatos);
            }
            catch (NotFoundException ex) 
            { 
                return NotFound(new { message = ex.Message });
            }

        }

        [HttpGet("ativo/{id:int}")]
        [ProducesResponseType(typeof(ContatoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterAtivoPorId(int id)
        {
            try
            {
                var contato = await _service.ObterPorIdAsync(id);
                return Ok(contato);
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPatch("desativar/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Desativar(int id)
        {
            try
            {
                await _service.DesativarAsync(id);
                return NoContent();
            }
            catch (NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
