using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pokedex.WebAPI.Models;

[Table("pkPokemon")]
public class Pokemon
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int IdUsuario { get; set; }

    [Required]
    public int IdPoke { get; set; }

    [Required]
    [Range(1, 100)]
    public int Level { get; set; }

    [Required]
    [MaxLength(20)]
    public string Nature { get; set; } = string.Empty;

    [Required]
    public int AbilityId { get; set; }

    public bool Shiny { get; set; } = false;

    [MaxLength(50)]
    public string? Form { get; set; }

    [Range(0, 252)]
    public int EvHP { get; set; } = 0;

    [Range(0, 252)]
    public int EvAtt { get; set; } = 0;

    [Range(0, 252)]
    public int EvDef { get; set; } = 0;

    [Range(0, 252)]
    public int EvSpA { get; set; } = 0;

    [Range(0, 252)]
    public int EvSpd { get; set; } = 0;

    [Range(0, 252)]
    public int EvSpe { get; set; } = 0;

    [Range(0, 31)]
    public int IvHP { get; set; } = 31;

    [Range(0, 31)]
    public int IvAtt { get; set; } = 31;

    [Range(0, 31)]
    public int IvDef { get; set; } = 31;

    [Range(0, 31)]
    public int IvSpA { get; set; } = 31;

    [Range(0, 31)]
    public int IvSpd { get; set; } = 31;

    [Range(0, 31)]
    public int IvSpe { get; set; } = 31;

    public Usuario? Usuario { get; set; }
}