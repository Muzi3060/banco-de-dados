using ExerciciosBancoDeDados.Models;
using Microsoft.EntityFrameworkCore;

namespace ExerciciosBancoDeDados.Aulas;

public static class Aula5Consultar
{
    public static void Executar()
    {
        using (var ctx = new AppDbContext())
        {
            var produtos = ctx
                .Produtos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .OrderBy(p => p.Categoria!.Nome)
                .ThenBy(p => p.Nome)
                .ToList();

            Console.WriteLine("--- SQL Gerado ---\n");
            Console.WriteLine(ctx.Produtos.ToQueryString());
            Console.WriteLine("\n--- Produtos ---\n");
            
            foreach (var produto in produtos)
                Console.WriteLine($"{produto.Nome} | {produto.Categoria!.Nome}");
        }

        using (var ctx = new AppDbContext())
        {
            var produtos = ctx
                .Produtos
                .AsNoTracking()
                .OrderBy(p => p.Categoria!.Nome)
                .ThenBy(p => p.Nome)
                .ToList();

            Console.WriteLine("\n--- SQL Gerado ---\n");
            Console.WriteLine(ctx.Produtos.ToQueryString());
            Console.WriteLine("\n--- Produtos ---\n");

            foreach (var produto in produtos)
                Console.WriteLine($"{produto.Nome} | {produto.Categoria?.Nome ?? "Sem Categoria"}");
        }

        using (var ctx = new AppDbContext())
        {
            var categorias = ctx
                .Categorias
                .AsNoTracking()
                .Include(c => c.Produtos)
                .ToList();

            foreach (var categoria in categorias)
            {
                Console.WriteLine($"\n{categoria.Nome} | {categoria.Produtos.Count}");
                foreach(var produto in categoria.Produtos)
                    Console.WriteLine($"  - {produto.Nome}");
            }
        }

        using (var ctx = new AppDbContext())
        {
            var categoria = ctx
                .Categorias
                .AsNoTracking()
                .Select(c => new
                {
                    c.Nome,
                    Total = c.Produtos.Count
                });
        }
    }
}