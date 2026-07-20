using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace origami.Domain.Entities
{
    [Table("join_tokens")]
    public class JoinToken
    {
        [Key]
        public long Id { get; set; }
        
        public string TempToken { get; set; }
        public string ROBLOSECURITY { get; set; }
        
    }
}
