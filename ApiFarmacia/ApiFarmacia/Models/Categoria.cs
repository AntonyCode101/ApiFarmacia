using System.ComponentModel.DataAnnotations;

namespace ApiFarmacia.Models;

public class Categoria
{
    [Key]
    public int Id {get; set;}
    [Required]
    public string Nome {get;set;} = string.Empty;

    public ICollection<Produto> Produtos {get;set;} = new List<Produto>();
}