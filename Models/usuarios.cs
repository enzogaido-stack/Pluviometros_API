using System.ComponentModel.DataAnnotations.Schema;

namespace Pluviometros_API.Models
{
    [Table("usuarios", Schema = "public")]
    public partial class Usuario
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("username")]
        public string Username { get; set; } = null!;

        [Column("password_hash")]
        public string PasswordHash { get; set; } = null!;
    }
}
