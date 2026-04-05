using API_Banco_Geral.Interface;
using API_Banco_Geral.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace API_Banco_Geral.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public UsuarioController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // GET: api/Usuario/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetById(int id)
        {
            var usuario = await _uow.Usuarios.GetByIdAsync(id);

            if (usuario == null)
                return NotFound(new { mensagem = "Usuário não encontrado." });

            return Ok(usuario);
        }

        // GET: api/Usuario
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetAll()
        {
            var usuarios = await _uow.Usuarios.GetAllAsync();

            if (usuarios == null || !usuarios.Any())
            {
                return Ok(new List<Usuario>()); // Retorna lista vazia em vez de erro
            }

            return Ok(usuarios);
        }

        [HttpGet("buscar-por-nome")]
        public async Task<IActionResult> GetPorNome(string termo)
        {
            var resultado = await _uow.Usuarios.Query
                .Where(u => u.Nome.Contains(termo))
                .ToListAsync();
            return Ok(resultado);
        }

        // GET: api/Usuario/cpf/12345678900
        [HttpGet("cpf/{cpf}")]
        public async Task<ActionResult<Usuario>> GetByCpf(string cpf)
        {
            var usuario = await _uow.Usuarios.GetByCPFAsync(cpf);

            if (usuario == null)
                return NotFound(new { mensagem = "CPF não cadastrado." });

            return Ok(usuario);
        }

        // POST: api/Usuario
        [HttpPost]
        public async Task<ActionResult<Usuario>> Create(Usuario usuario)
        {
            // 1. Validar se o CPF já existe para evitar duplicidade
            var usuarioExistente = await _uow.Usuarios.GetByCPFAsync(usuario.CPF);
            if (usuarioExistente != null)
                return Conflict(new { mensagem = "Este CPF já está cadastrado no sistema." });

            // 2. Definir datas iniciais
            usuario.DataCadastro = DateTime.Now;
            usuario.DataUltimoAcesso = DateTime.Now;

            // 3. Adicionar ao contexto via UoW
            await _uow.Usuarios.AddAsync(usuario);

            // 4. Salvar no banco
            if (await _uow.CommitAsync())
            {
                // Retorna 201 Created e o caminho para consultar o novo usuário
                return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, usuario);
            }

            return BadRequest(new { mensagem = "Erro ao cadastrar o usuário." });
        }

        // PUT: api/Usuario/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Usuario usuario)
        {
            if (id != usuario.Id)
                return BadRequest(new { mensagem = "ID da URL difere do ID do corpo." });

            // 1. Busca o usuário que já existe (ele entra no rastreamento do EF)
            var usuarioDb = await _uow.Usuarios.GetByIdAsync(id);

            if (usuarioDb == null)
                return NotFound(new { mensagem = "Usuário não encontrado." });

            // 2. Atualiza apenas as propriedades do objeto que já está sendo rastreado
            usuarioDb.Nome = usuario.Nome;
            usuarioDb.CPF = usuario.CPF;
            usuarioDb.Email = usuario.Email;
            usuarioDb.SenhaHash = usuario.SenhaHash;
            usuarioDb.DataUltimoAcesso = DateTime.Now; // Boa prática: atualizar o último acesso

            // 3. Não precisamos chamar o _uow.Usuarios.Update(usuarioDb) explicitamente 
            // porque o EF já está rastreando o 'usuarioDb'. 
            // Basta dar o Commit.

            if (await _uow.CommitAsync())
                return NoContent();

            return BadRequest(new { mensagem = "Nenhuma alteração foi salva no banco." });
        }

        // DELETE: api/Usuario/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // 1. Busca o usuário no banco para verificar existência
            var usuarioDb = await _uow.Usuarios.GetByIdAsync(id);

            if (usuarioDb == null)
            {
                return NotFound(new { mensagem = "Usuário não encontrado para exclusão." });
            }

            try
            {
                // 2. Remove do rastreamento do EF via Repositório
                _uow.Usuarios.Delete(usuarioDb);

                // 3. Efetiva a exclusão no banco de dados
                if (await _uow.CommitAsync())
                {
                    return NoContent(); // Retorno padrão 204 para deleção com sucesso
                }

                return BadRequest(new { mensagem = "Erro ao excluir o usuário do banco de dados." });
            }
            catch (Exception ex)
            {
                // Log de erro (opcional)
                return StatusCode(500, new { mensagem = "Erro interno ao processar a exclusão.", erro = ex.Message });
            }
        }
    }
}