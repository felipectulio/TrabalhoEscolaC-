using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Escola.Models;
using Escola.Repositories;
using Escola.Data;

namespace Escola
{
    public class Program
    {
        public static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA ESCOLA - TOPICOS 2026 ===");
                Console.WriteLine("1. Atividade 1: Produtos (Filtro Preço)");
                Console.WriteLine("2. Atividade 2: Clientes (Validação Email)");
                Console.WriteLine("3. Atividade 3: Cursos (Filtro Carga Horária)");
                Console.WriteLine("4. Atividade 4: Estoque (Desafio Negativo)");
                Console.WriteLine("5. Atividade 5: Professor e Cursos (1:N)");
                Console.WriteLine("6. Atividade 6: Pedido e Itens (1:N)");
                Console.WriteLine("0. Sair");
                Console.Write("\nEscolha uma opção: ");

                string opcao = Console.ReadLine() ?? "";

                try
                {
                    switch (opcao)
                    {
                        case "1": ExecutarAtividade1(); break;
                        case "2": ExecutarAtividade2(); break;
                        case "3": ExecutarAtividade3(); break;
                        case "4": ExecutarAtividade4(); break;
                        case "5": ExecutarAtividade5(); break;
                        case "6": ExecutarAtividade6(); break;
                        case "0": continuar = false; break;
                        default: Console.WriteLine("Opção inválida!"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[ERRO]: {ex.Message}");
                }

                if (continuar)
                {
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }
            }
        }

        static void ExecutarAtividade1()
        {
            var repo = new ProdutoRepository();
            Console.WriteLine("\n--- ATIVIDADE 1: PRODUTOS ---");
            repo.Inserir(new Produto { Nome = "Mouse", Preco = 50 });
            repo.Inserir(new Produto { Nome = "Monitor", Preco = 800 });
            var caros = repo.ListarAcimaDoPreco(100);
            Console.WriteLine("Produtos acima de R$ 100:");
            foreach (var p in caros) Console.WriteLine($"- {p.Nome}: R$ {p.Preco}");
        }

        static void ExecutarAtividade2()
        {
            var repo = new ClienteRepository();
            Console.WriteLine("\n--- ATIVIDADE 2: CLIENTES ---");
            Console.Write("Digite o email para cadastro: ");
            string email = Console.ReadLine() ?? "";
            repo.Adicionar(new Cliente { Nome = "Teste", Email = email });
            Console.WriteLine("Cliente cadastrado com sucesso!");
        }

        static void ExecutarAtividade3()
        {
            var repo = new CursoRepository();
            Console.WriteLine("\n--- ATIVIDADE 3: CURSOS ---");
            repo.Inserir(new Curso { Nome = "CSharp", CargaHoraria = 60 });
            repo.Inserir(new Curso { Nome = "Java", CargaHoraria = 30 });
            var filtrados = repo.ListarFiltrado(40);
            foreach (var c in filtrados) Console.WriteLine($"- {c.Nome}: {c.CargaHoraria}h");
        }

        static void ExecutarAtividade4()
        {
            var repo = new EstoqueRepository();
            Console.WriteLine("\n--- ATIVIDADE 4: ESTOQUE ---");
            repo.Inserir(new ItemEstoque { Nome = "Papel A4", Quantidade = 10 });
            Console.WriteLine("Estoque inicial de Papel A4: 10 unidades.");
            Console.Write("Quantidade para baixar: ");
            if (int.TryParse(Console.ReadLine(), out int qtd))
            {
                repo.BaixarEstoque(1, qtd);
                Console.WriteLine("Operação finalizada.");
            }
        }

        static void ExecutarAtividade5()
        {
            using var context = new AppDbContext();
            Console.WriteLine("\n--- ATIVIDADE 5: PROFESSOR E CURSOS ---");
            
            var prof = new Professor 
            { 
                Nome = "Carlos Silva",
                Cursos = new List<Curso> 
                { 
                    new Curso { Nome = "C# Básico", CargaHoraria = 40 },
                    new Curso { Nome = "Entity Framework", CargaHoraria = 20 }
                } 
            };

            context.Professores.Add(prof);
            context.SaveChanges();
            Console.WriteLine("Professor e cursos inseridos com sucesso!");
        }

        static void ExecutarAtividade6()
        {
            using var context = new AppDbContext();
            Console.WriteLine("\n--- ATIVIDADE 6: PEDIDO E ITENS ---");
            
            var pedido = new Pedido
            {
                Data = DateTime.Now,
                Itens = new List<ItemPedido>
                {
                    new ItemPedido { Produto = "Notebook", Quantidade = 1 },
                    new ItemPedido { Produto = "Mouse", Quantidade = 2 }
                }
            };

            context.Pedidos.Add(pedido);
            context.SaveChanges();

            // Desafio: Calcular total de itens
            var total = pedido.Itens.Sum(i => i.Quantidade);
            Console.WriteLine($"Pedido gerado com ID: {pedido.Id}");
            Console.WriteLine($"Total de itens no pedido: {total}");
        }
    }
}