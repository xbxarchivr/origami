using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace origami.Domain.Entities
{
    [Table("tokens")]
    public class Token
    {
        public long UserId { get; set; }
        [Key]
        public string ROBLOSECURITY { get; set; }
    }
}
