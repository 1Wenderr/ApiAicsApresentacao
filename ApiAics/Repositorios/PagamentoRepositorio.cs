using ApiAics.Repositorios.Interfaces;
using ApiAics.Models;
using ApiAics.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApiAics.Enums;


namespace ApiAics.Repositorios
{
    public class PagamentoRepositorio : IPagamentoRepositorio
    {
        private readonly SistemaAicsDbContext _DbContext;
        public PagamentoRepositorio(SistemaAicsDbContext sistemaAicsDbContext)
        {
            _DbContext = sistemaAicsDbContext;
        }
        public async Task<PagamentoModel> Adicionar(PagamentoModel pagamento)
        {
            await _DbContext.Pagamento.AddAsync(pagamento);
            await _DbContext.SaveChangesAsync();

            return pagamento;
        }

        public async Task<bool> Apagar(int id)
        {
            PagamentoModel pagamentoPorId = await BuscarPorId(id);
            if (pagamentoPorId == null)
            {
                throw new Exception($"Pagamento para o ID: {id} não foi encontrado.");
            }

            _DbContext.Pagamento.Remove(pagamentoPorId);
            await _DbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PagamentoModel> Atualizar(PagamentoModel pagamento, int id)
        {
            PagamentoModel pagamentoPorId = await BuscarPorId(id);
            if (pagamentoPorId == null)
            {
                throw new Exception($"Pagamento para o ID: {id} não foi encontrado.");
            }

            pagamentoPorId.Valor = pagamento.Valor;
            pagamentoPorId.DataPagamento = pagamento.DataPagamento;
            pagamentoPorId.Metodo = pagamento.Metodo;
            pagamentoPorId.Status = pagamento.Status;
            pagamentoPorId.PedidoId = pagamento.PedidoId;
            pagamentoPorId.UsuarioId = pagamento.UsuarioId;

            _DbContext.Pagamento.Update(pagamentoPorId);
            await _DbContext.SaveChangesAsync();

            return pagamentoPorId;
        }

        public async Task<bool> AtualizarStatus(int id, StatusPagamento novoStatus)
        {
            PagamentoModel pagamentoPorId = await BuscarPorId(id);
            if (pagamentoPorId == null)
            {
                throw new Exception($"Pagamento para o ID: {id} não foi encontrado.");
            }

            pagamentoPorId.Status = novoStatus;

            _DbContext.Pagamento.Update(pagamentoPorId);
            await _DbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PagamentoModel> BuscarPorId(int id)
        {
            return await _DbContext.Pagamento
        .Include(p => p.Pedido)
        .Include(p => p.Usuario)
        .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<PagamentoModel>> BuscarPorPedido(int pedidoId)
        {
            return await _DbContext.Pagamento
        .Include(p => p.Pedido)
        .Include(p => p.Usuario)
        .Where(p => p.PedidoId == pedidoId)
        .ToListAsync();
        }

        public async Task<List<PagamentoModel>> BuscarPorUsuario(int usuarioId)
        {
            return await _DbContext.Pagamento
        .Include(p => p.Pedido)
        .Include(p => p.Usuario)
        .Where(p => p.UsuarioId == usuarioId)
        .ToListAsync();
        }

        public async Task<List<PagamentoModel>> BuscarTodos()
        {
            return await _DbContext.Pagamento
        .Include(p => p.Pedido)
        .Include(p => p.Usuario)
        .ToListAsync();
        }
    }
}
