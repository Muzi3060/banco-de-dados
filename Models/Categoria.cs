namespace ExerciciosBancoDeDados.Models;

public class Categoria // tabela
{
    
    // colunas da tabela
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    
    // Propriedade de navegação.
    public List<Produto> Produtos { get; set; } = [];
}