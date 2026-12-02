using ExerciciosBancoDeDados.Models;

namespace ExerciciosBancoDeDados.Aulas;

public static class Aula5Gravar
{
    public static void Executar()
    {
        using (var contexto = new AppDbContext())
        {
            // var roupa = new Categoria // Criando os objetos Categoria
            // {
            //     Nome = "Roupas"
            // };
            //
            // var calcado = new Categoria
            // {
            //     Nome = "Calçados" 
            // };
            //
            // var camiseta = contexto.Produtos
            //     .First(p => p.Nome == "Camiseta");
            //
            // var tenis = contexto.Produtos
            //     .First(p => p.Nome == "Tênis");
            //
            //  Fazendo a propriedade categoria dos produtos apontarem para as categorias criadas
            
            // camiseta.Categoria = roupa;
            // tenis.Categoria = calcado; 
            
            // Adicionando a categoria roupas ao produto jaqueta, que já existe no banco de dados
            // var jaqueta = contexto.Produtos
            //     .First(p => p.Nome == "Jaqueta");
            //
            // jaqueta.Categoria = contexto.Categorias.First(c => c.Nome == "Roupas");
            
            // contexto.SaveChanges();
        }

        using (var ctx = new AppDbContext())
        {
            // var acessorios = new Categoria // Categoria Acessórios criada.
            // {
            //     Nome = "Acessórios"
            // };
            
            // var oculos = new Produto
            // {
            //     Nome = "Óculos",
            //     Preco = 1000.00m,
            //     Quantidade = 100,
            //     Categoria = ctx.Categorias.First(c => c.Nome == "Acessórios")
            // };
            
            // var bone = ctx.Produtos
            //     .First(p => p.Nome == "Boné");
            
            // bone.Categoria = acessorios;
            //
            // ctx.Add(oculos);
            // ctx.SaveChanges();
            
        }

        using (var ctx = new AppDbContext())
        {
            // var calca = ctx
            //     .Produtos
            //     .First(p => p.Nome == "Calça Jeans");
            //
            // var roupas = ctx.Categorias.First(c => c.Nome == "Roupas");
            //
            // roupas.Produtos.Add(calca); // liga o objeto de produto calca com a categoria roupas, adicionando a calça na lista de produtos da categoria roupas.
            // ctx.SaveChanges();
        }

        using (var ctx = new AppDbContext())
        {
            var meia = ctx.Produtos.First(p => p.Nome == "Meia");
            var roupas = ctx.Categorias.First(c => c.Nome == "Roupas");
            
            meia.CategoriaId = roupas.Id;
            ctx.SaveChanges();
        }
        
        using (var ctx = new AppDbContext())
        {
            var produtos = ctx.Produtos
                .OrderBy(p => p.Nome)
                .ToList();
            
            foreach(var produto in produtos)
                Console.WriteLine($"{produto.Nome} | {produto.CategoriaId}");
        }
    }
}