using API_Banco_Geral.Interface;
using API_Banco_Geral.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_Banco_Geral.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContaController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public ContaController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: api/Conta/usuario/1
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<Conta>>> GetContasPorUsuario(int usuarioId)
        {
            var contas = await _uow.Contas.GetByUsuarioIdAsync(usuarioId);
            return Ok(contas);
        }

        // GET: api/Conta/buscar?numeroConta=123&usuarioId=5
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Conta>>> GetByFiltro(
            [FromQuery] string? numeroConta,
            [FromQuery] int? usuarioId,
            [FromQuery] int? bancoId) // Adicionado parâmetro bancoId
        {
            // Iniciamos a query
            var query = _uow.Contas.Query;

            // Filtro por Número da Conta
            if (!string.IsNullOrWhiteSpace(numeroConta))
            {
                query = query.Where(c => c.NumeroConta.Contains(numeroConta));
            }

            // Filtro por Usuário
            if (usuarioId.HasValue && usuarioId > 0)
            {
                query = query.Where(c => c.UsuarioId == usuarioId.Value);
            }

            // NOVO: Filtro por Banco
            if (bancoId.HasValue && bancoId > 0)
            {
                query = query.Where(c => c.BancoId == bancoId.Value);
            }

            // Executa a busca no banco de dados
            // O erro na imagem acontecia por falta do 'using Microsoft.EntityFrameworkCore'
            var resultado = await query.ToListAsync();

            return Ok(resultado);
        }

        // GET: api/Conta
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Conta>>> GetAll()
        {
            // Busca todas as contas através do repositório
            // Se o seu repositório tiver o método GetAllAsync, use-o. 
            // Caso contrário, use a Query com ToListAsync()
            var contas = await _uow.Contas.Query.ToListAsync();

            if (contas == null || !contas.Any())
            {
                return NotFound(new { mensagem = "Nenhuma conta cadastrada." });
            }

            return Ok(contas);
        }

        // GET: api/Conta/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Conta>> GetById(int id)
        {
            var conta = await _uow.Contas.GetByIdAsync(id);

            if (conta == null) return NotFound(new { mensagem = "Conta não encontrada." });

            return Ok(conta);
        }

        // POST: api/Conta
        [HttpPost]
        public async Task<ActionResult<Conta>> Create(Conta conta)
        {
            // 1. Validar se o usuário existe
            var usuarioExiste = await _uow.Usuarios.GetByIdAsync(conta.UsuarioId);
            if (usuarioExiste == null)
                return BadRequest(new { mensagem = "Usuário inválido para abertura de conta." });

            // 2. Validar se o banco existe
            var bancoExiste = await _uow.Bancos.GetByIdAsync(conta.BancoId);
            if (bancoExiste == null)
                return BadRequest(new { mensagem = "O código do banco informado não existe." });

            // 3. Validar se já existe uma conta idêntica (Banco + Agencia + Numero)
            var contaDuplicada = await _uow.Contas.GetFullIdentificationAsync(conta.BancoId, conta.NumeroAgencia, conta.NumeroConta);
            if (contaDuplicada != null)
                return Conflict(new { mensagem = "Esta conta já está cadastrada no sistema." });

            // 4. Adicionar e commitar
            await _uow.Contas.AddAsync(conta);

            if (await _uow.CommitAsync())
            {
                return CreatedAtAction(nameof(GetById), new { id = conta.Id }, conta);
            }

            return BadRequest(new { mensagem = "Erro ao persistir os dados da conta." });
        }

        // PUT: api/Conta/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Conta conta)
        {
            if (id != conta.Id) return BadRequest();

            _uow.Contas.Update(conta);

            if (await _uow.CommitAsync()) return NoContent();

            return BadRequest(new { mensagem = "Erro ao atualizar a conta." });
        }

        // DELETE: api/Conta/5 (EXCLUIR)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConta(int id)
        {
            var conta = await _uow.Contas.GetByIdAsync(id);
            if (conta == null)
            {
                return NotFound(new { mensagem = "Conta não encontrado para exclusão." });
            }

            try
            {
                _uow.Contas.Delete(conta);
                await _uow.CommitAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao excluir conta", erro = ex.Message });
            }
        }
    }
}
