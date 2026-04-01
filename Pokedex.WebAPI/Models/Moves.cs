using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pokedex.WebAPI.Models;

[Table("pkMoves")]
public class Moves
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Column("pkpokemonid")]
    public int PkPokemonId { get; set; }

    [Required]
    public int MoveId { get; set; }

    [Required]
    [Range(1, 4)]
    public int Slot { get; set; }

    public Pokemon? Pokemon { get; set; }
}