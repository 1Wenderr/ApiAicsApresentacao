using ApiAics.Enums;
using ApiAics.Models;

namespace ApiAics.Repositorios.Interfaces
{
    public interface IPagamentoRepositorio
    {
        Task<PagamentoModel> Adicionar(PagamentoModel pagamento);
        Task<PagamentoModel> Atualizar(PagamentoModel pagamento, int id);
        Task<bool> Apagar(int id);
        Task<PagamentoModel> BuscarPorId(int id);
        Task<List<PagamentoModel>> BuscarTodos();
        Task<List<PagamentoModel>> BuscarPorUsuario(int usuarioId);
        Task<List<PagamentoModel>> BuscarPorPedido(int pedidoId);
        Task<bool> AtualizarStatus(int id, StatusPagamento novoStatus);
    }
}
