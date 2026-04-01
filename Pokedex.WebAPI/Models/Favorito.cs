using System.ComponentModel.DataAnnotations.Schema;

namespace Pokedex.WebAPI.Models;

[Table("pkFavoritos")]
public class Favorito
{
    [Column("idUsuario")]
    public int IdUsuario { get; set; }

    [Column("idpoke")]
    public int IdPoke { get; set; }

    public Usuario? Usuario { get; set; }
}