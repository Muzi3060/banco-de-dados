using Microsoft.EntityFrameworkCore;

namespace ExerciciosBancoDeDados.Models;

public class AppDbContext : DbContext // Representação do banco em memória
{
    public DbSet<Produto> Produtos { get; set; } // Representação da tabela em memória
    public DbSet<Categoria> Categorias { get; set; } // Representação da tabela em memória

    protected override void OnConfiguring(DbContextOptionsBuilder options) // Sobrescrevendo o método OnConfiguring para configurar o provedor de banco de dados e a string de conexão.
    {
        options.UseSqlite("Data Source=ExerciciosBancoDeDados.db"); // isso é uma string connection 
        // configurando o provedor SQlite com o arquivo de banco de dados ExerciciosBancoDeDados.db
    }
}