using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace origami.Domain.Entities
{
    [Table("tokens")]
    public class Token
    {
        [Key]
        public long Id { get; set; }
        public long UserId { get; set; }
        
        public string ROBLOSECURITY { get; set; }
    }
}
