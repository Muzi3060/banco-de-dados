using ExerciciosBancoDeDados.Models;
using Microsoft.EntityFrameworkCore;

namespace ExerciciosBancoDeDados.Aulas;

public static class Aula2Linq
{
    public static void Executar()
    {
        using (var db = new AppDbContext())
        {
            if (!db.Produtos.Any())
            {
                db.AddRange(
                    new Produto { Nome = "Camiseta", Preco = 29.99m, Quantidade = 10 },
                    new Produto { Nome = "Calça Jeans", Preco = 79.99m, Quantidade = 5 },
                    new Produto { Nome = "Tênis", Preco = 149.99m, Quantidade = 3 },
                    new Produto { Nome = "Jaqueta", Preco = 199.99m, Quantidade = 3 },
                    new Produto { Nome = "Meia", Preco = 9.99m, Quantidade = 1 },
                    new Produto { Nome = "Boné", Preco = 19.99m, Quantidade = 0 }
                );

                db.SaveChanges();
                Console.WriteLine("Produtos cadastrados.\n");
            } else 
            {
                Console.WriteLine("Produtos já existem no banco de dados.");
            }
        }

        using (var db = new AppDbContext())
        {
            // Exemplo de consulta com Where e OrderBy
            var consulta = db.Produtos.Where
                (p => p.Quantidade < 5).OrderBy
                (p => p.Quantidade);
            
            Console.WriteLine("--- SQL da consulta de estoque baixo ---");
            Console.WriteLine(consulta.ToQueryString());
            
            Console.WriteLine("\n--- Estoque baixo (menos de 5) ---");
            foreach (var produto in consulta)
            {
                Console.WriteLine($"Id: {produto.Id} | {produto.Nome} | {produto.Quantidade}");
            }
        }

        using (var db = new AppDbContext())
        {
            var consulta = db.Produtos.Where
                (p => p.Quantidade > 0 &&  p.Quantidade < 10).OrderBy
                (p => p.Quantidade);
            Console.WriteLine("\n--- Acabando (entre 1 e 9 ---");
            
            foreach(var produto in consulta)
            {
                Console.WriteLine($"Id: {produto.Id} | {produto.Nome} | {produto.Quantidade}");
            }
        }
    }
    
    
}