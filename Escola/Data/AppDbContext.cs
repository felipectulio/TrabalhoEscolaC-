using Microsoft.EntityFrameworkCore;
using Escola.Models;

namespace Escola.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Estudante> Estudantes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Professor> Professores { get; set; }
        public DbSet<ItemEstoque> Estoque { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemPedido> ItensPedidos { get; set; } 

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Use a string que funcionou no seu PC (usuário felipe e senha 123)
            string connectionString = "server=localhost;database=cadastro_db;user=felipe;password=123";
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }
    }
}