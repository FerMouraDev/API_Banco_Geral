using API_Banco_Geral.Interface;
using API_Banco_Geral.Model;
using Microsoft.AspNetCore.Mvc;
using static API_Banco_Geral.Enum.Enum;
using Microsoft.EntityFrameworkCore;

namespace API_Banco_Geral.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransferenciaController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public TransferenciaController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        [HttpGet("filtrar")]
        public async Task<ActionResult<IEnumerable<Transferencia>>> GetFiltrado([FromQuery] int? origemId, [FromQuery] int? destinoId)
        {
            // CORREÇÃO: Utiliza o repositório dentro da Unit of Work
            // Certifique-se de que implementou o método 'GetFiltradoAsync' na sua Interface/Repositorio
            var resultado = await _uow.Transferencias.GetFiltradoAsync(origemId, destinoId);
            return Ok(resultado);
        }

        // POST: api/Transferencia/processar
        [HttpPost("processar")]
        public async Task<IActionResult> ProcessarOperacao([FromBody] Transferencia transferencia)
        {
            // 1. Validar Contas
            var contaOrigem = await _uow.Contas.GetByIdAsync(transferencia.ContaOrigemId.Value);
            var contaDestino = await _uow.Contas.GetByIdAsync(transferencia.ContaDestinoId.Value);

            if (contaOrigem == null || contaDestino == null)
                return BadRequest(new { mensagem = "Contas de origem ou destino não encontradas." });

            // 2. Lógica baseada no seu Enum.TipoOperacao
            // Exemplo: Se for PIX (4) ou Transferência (3), precisa validar saldo
            if (transferencia.TipoOperacao == Enum.Enum.TipoOperacao.PIX ||
                transferencia.TipoOperacao == Enum.Enum.TipoOperacao.Transferencia)
            {
                if (contaOrigem.Saldo < transferencia.Valor)
                    return BadRequest(new { mensagem = "Saldo insuficiente para esta operação." });

                contaOrigem.Saldo -= transferencia.Valor;
                contaDestino.Saldo += transferencia.Valor;
            }

            // 3. Definir Status usando seu Enum.StatusTransferencia
            transferencia.Status = Enum.Enum.StatusTransferencia.Concluida;
            transferencia.DataOperacao = DateTime.Now;

            // 4. Persistir
            await _uow.Transferencias.AddAsync(transferencia);
            _uow.Contas.Update(contaOrigem);
            _uow.Contas.Update(contaDestino);

            if (await _uow.CommitAsync())
                return Ok(new { mensagem = "Operação realizada com sucesso!", id = transferencia.Id });

            return BadRequest(new { mensagem = "Erro ao processar a transação no banco de dados." });
        }

        // GET: api/Transferencia/historico/{contaId}
        [HttpGet("historico/{contaId}")]
        public async Task<ActionResult<IEnumerable<Transferencia>>> GetHistorico(int contaId)
        {
            // Busca todas onde a conta participou (como origem ou destino)
            var historico = await _uow.Transferencias.Query
                .Where(t => t.ContaOrigemId == contaId || t.ContaDestinoId == contaId)
                .OrderByDescending(t => t.DataOperacao)
                .ToListAsync();

            return Ok(historico);
        }

        // GET: api/Transferencia/extrato/5
        [HttpGet("extrato/{contaId}")]
        public async Task<ActionResult<IEnumerable<Transferencia>>> GetExtrato(int contaId)
        {
            var extrato = await _uow.Transferencias.GetExtratoAsync(contaId);
            return Ok(extrato);
        }

        // GET: api/Transferencia
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transferencia>>> GetTodas()
        {
            // Busca todas as transferências do banco via Unit of Work
            var transferencias = await _uow.Transferencias.GetAllAsync();
            return Ok(transferencias);
        }

        // POST: api/Transferencia/pix
        [HttpPost("pix")]
        public async Task<ActionResult> EfetuarPix(Transferencia transferencia)
        {
            // 1. Validar Contas
            var contaOrigem = await _uow.Contas.GetByIdAsync(transferencia.ContaOrigemId ?? 0);
            var contaDestino = await _uow.Contas.GetByIdAsync(transferencia.ContaDestinoId ?? 0);

            if (contaOrigem == null || contaDestino == null)
                return BadRequest(new { mensagem = "Conta de origem ou destino inválida." });

            if (transferencia.Valor <= 0)
                return BadRequest(new { mensagem = "O valor da transferência deve ser maior que zero." });

            // 2. Validar Saldo
            if (contaOrigem.Saldo < transferencia.Valor)
                return BadRequest(new { mensagem = "Saldo insuficiente para realizar a operação." });

            // 3. Lógica de Negócio (Débito e Crédito)
            contaOrigem.Saldo -= transferencia.Valor;
            contaDestino.Saldo += transferencia.Valor;

            _uow.Contas.Update(contaOrigem);
            _uow.Contas.Update(contaDestino);

            // 4. Registrar a Transferência
            transferencia.DataOperacao = DateTime.Now;
            transferencia.Status = StatusTransferencia.Concluida;
            await _uow.Transferencias.AddAsync(transferencia);

            // 5. Registrar Histórico de Auditoria (Opcional, mas recomendado)
            var historico = new HistoricoAuditoria
            {
                UsuarioId = contaOrigem.UsuarioId,
                Acao = "PIX_ENVIADO",
                DescricaoDetalhada = $"PIX de R$ {transferencia.Valor} enviado para conta {contaDestino.NumeroConta}",
                DataEvento = DateTime.Now
            };
            await _uow.Historicos.AddAsync(historico);

            // 6. Persistir tudo no Banco (Atomicidade via UoW)
            if (await _uow.CommitAsync())
            {
                return Ok(new { mensagem = "Transferência realizada com sucesso!", transferenciaId = transferencia.Id });
            }

            return BadRequest(new { mensagem = "Erro ao processar a transferência no banco de dados." });
        }
    }
}