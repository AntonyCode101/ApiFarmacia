using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiFarmacia.Models;

public class Produto
{
    [Key]
    public int Id {get; set;}
    [Required]
    public string Nome {get;set;} = string.Empty;
    [Required]
    public decimal Preco {get;set;}
    [Required]
    public int Quantidade {get;set;}
    [Required]
    public bool exigeReceita {get;set;}

    public int? CategoriaId {get;set;}
    [JsonIgnore]
    public Categoria? Categoria {get;set;}
}