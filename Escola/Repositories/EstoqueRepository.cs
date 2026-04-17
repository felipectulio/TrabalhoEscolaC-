using System;
using System.Collections.Generic;
using System.Linq;
using Escola.Models;
using Escola.Data;

namespace Escola.Repositories
{
    public class EstoqueRepository
    {
        private readonly AppDbContext _context = new AppDbContext();
        public void Inserir(ItemEstoque item)
        {
            _context.Estoque.Add(item);
            _context.SaveChanges();
        }
        public void BaixarEstoque(int id, int quantidadeParaSair)
        {
            var item = _context.Estoque.Find(id);
            if (item != null)
            {
                if (item.Quantidade < quantidadeParaSair)
                {
                    throw new Exception($"Saldo insuficiente! Estoque atual: {item.Quantidade}");
                }

                item.Quantidade -= quantidadeParaSair;
                _context.SaveChanges();
            }
        }
        public List<ItemEstoque> ListarEstoqueBaixo(int limite)
        {
            return _context.Estoque.Where(i => i.Quantidade < limite).ToList();
        }
    }
}