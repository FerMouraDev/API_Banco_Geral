using API_Banco_Geral.Interface;
using API_Banco_Geral.Model;
using Microsoft.AspNetCore.Mvc;

namespace API_Banco_Geral.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BancoController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public BancoController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: api/Banco
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Banco>>> GetBancos()
        {
            var bancos = await _uow.Bancos.GetAllAsync();
            return Ok(bancos);
        }

        // GET: api/Banco/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Banco>> GetBanco(int id)
        {
            var banco = await _uow.Bancos.GetByIdAsync(id);

            if (banco == null)
            {
                return NotFound(new { mensagem = "Banco não encontrado." });
            }

            return Ok(banco);
        }

        // POST: api/Banco (INSERIR)
        [HttpPost]
        public async Task<ActionResult<Banco>> PostBanco([FromBody] Banco banco)
        {
            if (banco == null) return BadRequest();

            try
            {
                await _uow.Bancos.AddAsync(banco);
                await _uow.CommitAsync(); // IMPORTANTE: Commita a transação no banco

                return CreatedAtAction(nameof(GetBanco), new { id = banco.Id }, banco);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao salvar banco", erro = ex.Message });
            }
        }

        // PUT: api/Banco/5 (ATUALIZAR)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBanco(int id, [FromBody] Banco banco)
        {
            if (id != banco.Id)
            {
                return BadRequest(new { mensagem = "O ID enviado na URL é diferente do ID do corpo da requisição." });
            }

            try
            {
                _uow.Bancos.Update(banco);
                await _uow.CommitAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar banco", erro = ex.Message });
            }
        }

        // DELETE: api/Banco/5 (EXCLUIR)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBanco(int id)
        {
            var banco = await _uow.Bancos.GetByIdAsync(id);
            if (banco == null)
            {
                return NotFound(new { mensagem = "Banco não encontrado para exclusão." });
            }

            try
            {
                _uow.Bancos.Delete(banco);
                await _uow.CommitAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao excluir banco", erro = ex.Message });
            }
        }

        // GET: api/Banco/numero/033
        [HttpGet("numero/{numero}")]
        public async Task<ActionResult<Banco>> GetByNumero(string numero)
        {
            var banco = await _uow.Bancos.GetByNumeroAsync(numero);

            if (banco == null)
            {
                return NotFound(new { mensagem = $"Banco com número {numero} não encontrado." });
            }

            return Ok(banco);
        }
    }
}