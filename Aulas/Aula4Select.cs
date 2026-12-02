using ExerciciosBancoDeDados.Models;
using ExerciciosBancoDeDados.Models;
using Microsoft.EntityFrameworkCore;

namespace ExerciciosBancoDeDados.Aulas;

public static class Aula4Select
{
    public static void Executar()
    {
        using (var db = new AppDbContext())
        {
            // Exemplo de consulta com Select
            // Tipo anônimo é usado para selecionar apenas os campos desejados, sem precisar criar uma classe específica para isso.
            var anonimo = db.Produtos
                .OrderBy(p => p.Nome)
                .Select(p => new { p.Nome, p.Preco });
            // para cada objeto dentro de anonimo, pegue o nome e o preço atual deles e crie novos objetos anonimos com essas informaçõe

            Console.WriteLine("--- SQL do relatório A ---");
            Console.WriteLine(anonimo.ToQueryString());

            Console.WriteLine("\n A: Tabela de preços ---");

            foreach (var item in anonimo)
            {
                Console.WriteLine($"{item.Nome} | {item.Preco}");
            }
        }
        
        using (var db = new AppDbContext()) // usando dto 
        {

            var resumos = db.Produtos
                .Where(p => p.Quantidade > 0)
                .OrderBy(p => p.Nome)
                .Select(p => new ProdutoResumoDto(p.Nome, p.Quantidade));

            foreach (var item in resumos)
            {
                Console.WriteLine(item);
            }
        }

        using (var db = new AppDbContext()) // usando tipo anônimo
        {

            var anonimo = db.Produtos
                .OrderBy(p => p.Nome)
                .Select(p => new
                {
                    p.Nome,
                    ValorEmEstoque = p.Preco * p.Quantidade
                });

            Console.WriteLine("\n--- C: Valor por produto ---");
            foreach (var item in anonimo)
            {
                Console.WriteLine($"{item.Nome} | {item.ValorEmEstoque:C}");
            }
        }
    }
}