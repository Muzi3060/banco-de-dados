using ExerciciosBancoDeDados.Models;
using ExerciciosBancoDeDados.Models;

namespace ExerciciosBancoDeDados.Aulas;

public static class Aulas4Resumos
{
    public static void Executar()
    {
        using var db = new AppDbContext();

        Console.WriteLine("--- Painel do estoque ---");
        var contagem = db.Produtos.Count();
            
        Console.WriteLine($"Total de produtos: {contagem}");
            
        var estoqueBaixo = db.Produtos.Count(p => p.Quantidade == 0);
        Console.WriteLine($"Produtos sem estoque: {estoqueBaixo}");
            
        var temEstoqueOuNao = db.Produtos.Any(p => p.Quantidade == 0);
        Console.WriteLine($"Existe algum produto sem estoque? (sim/não): {temEstoqueOuNao}");

        var produtosMaisUnidades = db.Produtos.Any(p => p.Quantidade > 20);
        Console.WriteLine($"Existe algum produto com mais de 20 unidades? (sim/não): {produtosMaisUnidades}");
            
        var totalUnidadesEstoque = db.Produtos.Sum(p => p.Quantidade);
        Console.WriteLine($"Total de unidades em estoque: {totalUnidadesEstoque}");
            
        var mediaUnidadesPorProduto = db.Produtos.Average(p => p.Quantidade);
        Console.WriteLine($"Média de unidades por produto: {mediaUnidadesPorProduto:F2}");
            
        var maiorQuantidade = db.Produtos.Max(p => p.Quantidade);
        var menorQuantidade = db.Produtos.Min(p => p.Quantidade);
        Console.WriteLine($"Maior quantidade em estoque: {maiorQuantidade}");
        Console.WriteLine($"Menor quantidade em estoque: {menorQuantidade}");

        var nomeProdutoMaiorUnidades = db.Produtos.
            Where(p => p.Quantidade == maiorQuantidade).
            Select(p => p.Nome).
            FirstOrDefault(); 
        Console.WriteLine($"Nome do produto com maior quantidade em estoque: {nomeProdutoMaiorUnidades}");

        Console.WriteLine("\n--- Extra ---");    
        
        var valorTotalEstoque = db.Produtos.Sum(p => p.Preco * p.Quantidade);
        Console.WriteLine($"Valor total do estoque: {valorTotalEstoque:C}");
    }
}