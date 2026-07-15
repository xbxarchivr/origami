using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace origami.Domain.Entities
{
    [Table("join_tokens")]
    public class JoinToken
    {
        public long UserId { get; set; }
        [Key]
        public string TempToken { get; set; }
        public string ROBLOSECURITY { get; set; }
        
    }
}
