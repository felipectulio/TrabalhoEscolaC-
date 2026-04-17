using System;
using System.Collections.Generic;
using System.Linq;
using Escola.Models;
using Escola.Data;

namespace Escola.Repositories
{
    public class ProdutoRepository
    {
        private readonly AppDbContext _context = new AppDbContext();
        public void Inserir(Produto p) 
        { 
            _context.Produtos.Add(p); 
            _context.SaveChanges(); 
        }
        public List<Produto> ListarAcimaDoPreco(double precoMinimo)
        {
            return _context.Produtos.Where(p => p.Preco > precoMinimo).ToList();
        }
    }
}