namespace ExerciciosBancoDeDados.Models;

public class Produto
{
    // Colunas da tabela
    public int Id { get; set; } 
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
    
    // Chave estrangeira 
    public int? CategoriaId { get; set; }
    
    // propriedade de navegação.
    public Categoria? Categoria { get; set; }
    
}