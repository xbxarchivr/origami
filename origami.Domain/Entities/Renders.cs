using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace origami.Domain.Entities
{
    [Table("renders")]
    public class Render
    {
        [Key]
        public long Id { get; set; }
        public long UserId { get; set; }
        public long AssetId { get; set; }
        public string Type { get; set; }
        public string Url { get; set; }
    }
}
