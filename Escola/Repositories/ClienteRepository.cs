using System;
using System.Collections.Generic;
using System.Linq;
using Escola.Models;
using Escola.Data;

namespace Escola.Repositories
{
    public class ClienteRepository
    {
        private readonly AppDbContext _context = new AppDbContext();
        public void Adicionar(Cliente c)
        {
            if (string.IsNullOrEmpty(c.Email) || !c.Email.Contains("@"))
            {
                throw new Exception("E-mail inválido! O cliente não foi salvo.");
            }

            _context.Clientes.Add(c);
            _context.SaveChanges();
        }
        public List<Cliente> Listar()
        {
            return _context.Clientes.ToList();
        }
        public Cliente? BuscarPorEmail(string email)
        {
            return _context.Clientes.FirstOrDefault(c => c.Email == email);
        }
        public void Atualizar(Cliente cliente)
        {
            var existente = _context.Clientes.Find(cliente.Id);
            if (existente != null)
            {
                existente.Nome = cliente.Nome;
                existente.Email = cliente.Email;
                _context.SaveChanges();
            }
        }
        public void Remover(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                _context.SaveChanges();
            }
        }
    }
}