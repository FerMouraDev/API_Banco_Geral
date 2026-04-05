using API_Banco_Geral.Interface;
using API_Banco_Geral.Model;
using Microsoft.AspNetCore.Mvc;

namespace API_Banco_Geral.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistoricoController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public HistoricoController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // NOVO MÉTODO: GET: api/Historico/filtrar?usuarioId=1
        [HttpGet("filtrar")]
        public async Task<ActionResult<IEnumerable<HistoricoAuditoria>>> GetFiltrado([FromQuery] int? usuarioId)
        {
            // Se o ID for nulo ou 0, buscamos todos os registros para preencher a grade inicialmente
            if (!usuarioId.HasValue || usuarioId == 0)
            {
                var todos = await _uow.Historicos.GetAllAsync();
                return Ok(todos);
            }

            // Caso contrário, filtra pelo ID do usuário selecionado no ComboBox
            var historicos = await _uow.Historicos.GetByUsuarioIdAsync(usuarioId.Value);

            if (historicos == null || !historicos.Any())
            {
                // Retorna lista vazia em vez de erro para evitar pop-ups chatos no VB.NET
                return Ok(new List<HistoricoAuditoria>());
            }

            return Ok(historicos);
        }

        // GET: api/Historico/usuario/1
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<HistoricoAuditoria>>> GetByUsuario(int usuarioId)
        {
            // Verifica se o usuário existe antes de buscar o histórico
            var usuario = await _uow.Usuarios.GetByIdAsync(usuarioId);
            if (usuario == null)
            {
                return NotFound(new { mensagem = "Usuário não encontrado para consulta de histórico." });
            }

            var historicos = await _uow.Historicos.GetByUsuarioIdAsync(usuarioId);
            return Ok(historicos);
        }

        // POST: api/Historico
        // Nota: Geralmente o histórico é gravado automaticamente por outros serviços, 
        // mas deixei o POST aqui caso precise registrar eventos manuais.
        [HttpPost]
        public async Task<ActionResult<HistoricoAuditoria>> Create(HistoricoAuditoria historico)
        {
            if (historico.UsuarioId <= 0)
            {
                return BadRequest(new { mensagem = "O ID do usuário é obrigatório para auditoria." });
            }

            // Garante que a data do evento seja a do servidor no momento da inserção
            historico.DataEvento = DateTime.Now;

            await _uow.Historicos.AddAsync(historico);

            if (await _uow.CommitAsync())
            {
                return Ok(new { mensagem = "Evento de auditoria registrado com sucesso." });
            }

            return BadRequest(new { mensagem = "Erro ao registrar auditoria." });
        }
    }
}