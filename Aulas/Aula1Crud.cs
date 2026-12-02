using ExerciciosBancoDeDados.Models;

namespace ExerciciosBancoDeDados.Aulas;

public static class Aula1Crud
{
    public static void Executar()
    {
        using (var db = new AppDbContext()) // primeiro contexto -- Usado para adicionar produtos no banco de dados
        {
            // instanciando o contexto do banco de dados

            Console.WriteLine("Contexto criado!");

            // Criando produtos para adicionar no banco de dados
            var produto1 = new Produto { Nome = "Teclado", Preco = 150.00m, Quantidade = 10 };
            var produto2 = new Produto { Nome = "Mouse", Preco = 80.00m, Quantidade = 25 };
            var produto3 = new Produto { Nome = "Monitor", Preco = 900.00m, Quantidade = 5 };
        
            if (!db.Produtos.Any()) // Se a tabela Produtos estiver vazia, adiciona os produtos no banco de dados
            {
                Console.WriteLine("Adicionando produtos...");
                db.Produtos.Add(produto1);
                db.Produtos.Add(produto2);
                db.Produtos.Add(produto3);
                Console.WriteLine($"Id do teclado antes de salvar: {produto1.Id}"); // Id do teclado antes de salvar: 0
                db.SaveChanges(); // salva as alterações no banco de dados
                Console.WriteLine($"Id do teclado depois de salvar: {produto1.Id}"); // Id do teclado depois de salvar: 1
            }
            else
            {
                Console.WriteLine("Produtos já existem no banco de dados.");
            }
        
        }

        using (var db = new AppDbContext()) // Segundo contexto -- Usado para alterar o Preço para 170.
        {
            Console.WriteLine("Contexto A criado!");

            var busca = db.Produtos.Find(7); // Vá a tabela Produtos e busque o produto com Id 7. Se não encontrar, retorna null.
            
            if (busca is not null)
            {
                var precoAntigo = busca.Preco;
                var novoPreco = 150.00m;

                if (precoAntigo == novoPreco)
                {
                    Console.WriteLine("Preço não teve alteração.");
                }
                else
                {
                    busca.Preco = novoPreco;
                    db.SaveChanges();
                    Console.WriteLine($"{busca.Nome}: Preço alterado de {precoAntigo:F2} para {busca.Preco:F2}.");
                }
            }
            else
            {
                Console.WriteLine("Produto não encontrado.");
            }
        }

        using (var db = new AppDbContext()) // Terceiro contexto -- Usado para remover o produto encontrado na busca
        {
            Console.WriteLine("Contexto B criado!");

            var busca = db.Produtos.FirstOrDefault(b => b.Nome == "Mouse");

            if (busca is not null)
            {
                db.Produtos.Remove(busca);
                db.SaveChanges();
                Console.WriteLine($"{busca.Nome} removido do banco.");
            }
            else
            {
                Console.WriteLine("Produto não encontrado.");
            }
        }

        using (var db = new AppDbContext()) // Quarto contexto -- Usado para tentar localizar o id 999 sem quebrar
        {
            Console.WriteLine("Contexto C criado!");
            const int idBusca = 999;
            var busca = db.Produtos.Find(idBusca);

            Console.WriteLine(busca is null
                ? $"Produto {idBusca} não encontrado."
                : $"Produto encontrado: {busca.Nome} - Preço: {busca.Preco:F2}");
        }

        using (var db = new AppDbContext()) // Quinto contexto -- Usado para consultar produtos no banco de dados
        {

            Console.WriteLine("Contexto D criado!");
            
            var consulta = db.Produtos.OrderBy(p => p.Nome).ToList();

            foreach (var produto in consulta)
            {
                Console.WriteLine($"Id {produto.Id} | Nome {produto.Nome} | Preço {produto.Preco:F2} | Quantidade {produto.Quantidade}");
            }
        }
    }
}