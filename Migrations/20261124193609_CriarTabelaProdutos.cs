using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExerciciosBancoDeDados.Migrations;

/// <inheritdoc />
public partial class _20261124193609_CriarTabelaProdutos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder) // Esse método é responsável por criar a tabela Produtos no banco de dados. Ele é chamado quando a migração é aplicada.
    {
        // Essa linha cria a tabela Produtos. Com o nome da propriedade do DbSet no AppDbContext. O nome da tabela será Produtos.
        migrationBuilder.CreateTable(
            name: "Produtos", 
            columns: table => new
            {
                // Essa linha define a coluna Id como do tipo INTEGER e usa o Not Null.
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),  // Essa linha faz a autoincrementação do Id, ou seja, o Id será gerado automaticamente pelo banco de dados.
                Nome = table.Column<string>(type: "TEXT", nullable: false), // Essa linha define a coluna Nome como do tipo TEXT e usa o Not Null.
                Preco = table.Column<decimal>(type: "TEXT", nullable: false), // Essa linha define a coluna Preco como do tipo TEXT e usa o Not Null. O tipo TEXT é usado para armazenar valores decimais no SQLite.
                Quantidade = table.Column<int>(type: "INTEGER", nullable: false) // Essa linha define a coluna Quantidade como do tipo INTEGER e usa o Not Null.
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Produtos", x => x.Id); // Essa linha define a chave primária da tabela como a coluna Id.
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable( // Essa linha de código é responsável por remover a tabela Produtos do banco de dados caso seja necessário desfazer a migração.
            name: "Produtos");
    }
}
