using ExerciciosBancoDeDados.Models;
using Microsoft.EntityFrameworkCore;

namespace ExerciciosBancoDeDados.Aulas;

public static class Aula4BancoMemoria
{
    public static void Executar()
    {
        using (var db = new AppDbContext())
        {
            var produtos = db.Produtos
                .Where(p => p.Quantidade < 5)
                .OrderBy(p => p.Nome)
                .ThenBy(p => p.Id);

            Console.WriteLine("--- A: SQL (Filtro no banco) ---");
            Console.WriteLine(produtos.ToQueryString());

            Console.WriteLine("\n--- A: Estoque baixo (filtrado no banco) ---");
            var consulta = produtos.ToList();
            
            foreach (var produto in consulta)
            {
                Console.WriteLine($"{produto.Nome} | {produto.Quantidade}");
            }
        }

        using (var db = new AppDbContext())
        {
            var produtos = db.Produtos.ToList();

            Console.WriteLine("\n--- B: Estoque baixo (filtrado na memória) ---");
            Console.WriteLine($"Produtos que vieram do banco: {produtos.Count}");
            
            var consulta = produtos
                .Where(p => p.Quantidade < 5)
                .OrderBy(p => p.Nome)
                .ThenBy(p => p.Id)
                .ToList();

            foreach (var produto in consulta)
            {
                Console.WriteLine($"{produto.Nome} | {produto.Quantidade}");
            }
        }
        
        using (var db = new AppDbContext())
        {
            try
            {
                var produtos = db.Produtos
                    .Where(p => NomeCurto(p.Nome))
                    .OrderBy(p => p.Nome)
                    .ThenBy(p => p.Id)
                    .ToList();
            } catch (Exception ex)
            {
                Console.WriteLine("\n--- C: Versão 1 (método próprio no banco) ---");
                Console.WriteLine(ex.Message);
            }
        }

        using (var db = new AppDbContext())
        {
            var produtos = db.Produtos
                .OrderBy(p => p.Nome)
                .ToList()
                .Where(p => NomeCurto(p.Nome))
                .ToList();

            Console.WriteLine("\n--- C: Versão 2 (corrigida) ---");
            
            foreach (var produto in produtos)
            {
                Console.WriteLine(produto.Nome);
            }
        }
    }
    static bool NomeCurto(string nome) => nome.Length <= 5;
}