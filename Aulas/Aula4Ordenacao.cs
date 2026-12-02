using ExerciciosBancoDeDados.Models;
using Microsoft.EntityFrameworkCore;

namespace ExerciciosBancoDeDados.Aulas;

public static class Aula4Ordenacao
{
    public static void Executar()
    {
        using (var db = new AppDbContext())
        {
            var produtos = db.Produtos
                .OrderByDescending(p => p.Quantidade)
                .ThenBy(p => p.Nome);
            
            Console.WriteLine("--- Consulta SQL Gerada --- ");
            Console.WriteLine(produtos.ToQueryString());

            Console.WriteLine("\n--- Produtos Ordenados A ---");
            foreach(var produto in produtos)
            {
                Console.WriteLine($"{produto.Nome} | {produto.Quantidade}");
            }
        }
        
        using (var db = new AppDbContext())
        {
            var produtos = db.Produtos
                .OrderByDescending(p => p.Quantidade)
                .ThenBy(p => p.Nome)
                .Take(3); // Pega os 3 primeiros produtos com maior quantidade e, em caso de empate, ordena pelo nome.

            Console.WriteLine("\n--- Produtos Ordenados B ---");
            foreach(var produto in produtos)
            {
                Console.WriteLine($"{produto.Nome} | {produto.Quantidade}");
            }
        }

        using (var db = new AppDbContext())
        {
            for (var pagina = 1; pagina <= 4; pagina++)
            {
                
                var produtos = db.Produtos
                    .OrderBy(p => p.Nome)
                    .ThenBy(p => p.Id)
                    .Skip((pagina - 1) * 2) // Pula os produtos das páginas anteriores, considerando que cada página terá 2 produtos.
                    .Take(2); // Pega os 2 produtos da página atual.

                if (produtos.Any())
                {
                    Console.WriteLine($"\n--- Produtos Ordenados C - Pagina {pagina} ---");
                    foreach(var produto in produtos)
                    {
                        Console.WriteLine(produto.Nome);
                    }
                }
                else
                {
                    Console.WriteLine("\n--- Nenhum produto encontrado ---");
                }
            }
        }
    }
}