using ApiAics.Models;
using ApiAics.Repositorios.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ApiAics.Enums;

namespace ApiAics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagamentoController : ControllerBase
    {
        private readonly IPagamentoRepositorio _pagamentoRepositorio;

        public PagamentoController(IPagamentoRepositorio pagamentoRepositorio)
        {
            _pagamentoRepositorio = pagamentoRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<PagamentoModel>>> BuscarTodos()
        {
            var pagamentos = await _pagamentoRepositorio.BuscarTodos();
            return Ok(pagamentos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PagamentoModel>> BuscarPorId(int id)
        {
            var pagamento = await _pagamentoRepositorio.BuscarPorId(id);
            if (pagamento == null) return NotFound($"Pagamento com ID {id} não encontrado.");

            return Ok(pagamento);
        }

        [HttpPost]
        public async Task<ActionResult<PagamentoModel>> Adicionar([FromBody] PagamentoModel pagamentoModel)
        {
            var pagamento = await _pagamentoRepositorio.Adicionar(pagamentoModel);
            return CreatedAtAction(nameof(BuscarPorId), new { id = pagamento.Id }, pagamento);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PagamentoModel>> Atualizar(int id, [FromBody] PagamentoModel pagamentoModel)
        {
            pagamentoModel.Id = id;
            var pagamento = await _pagamentoRepositorio.Atualizar(pagamentoModel, id);
            return Ok(pagamento);
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult> AtualizarStatus(int id, [FromBody] StatusPagamento novoStatus)
        {
            bool atualizado = await _pagamentoRepositorio.AtualizarStatus(id, novoStatus);
            if (!atualizado) return NotFound($"Pagamento com ID {id} não encontrado.");

            return Ok($"Status do pagamento {id} atualizado para {novoStatus}");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Apagar(int id)
        {
            bool apagado = await _pagamentoRepositorio.Apagar(id);
            if (!apagado) return NotFound($"Pagamento com ID {id} não encontrado.");

            return Ok($"Pagamento com ID {id} foi removido com sucesso.");
        }
    }
}

