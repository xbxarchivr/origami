using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace origami.Domain.Entities
{
    [Table("assets_versions")]
    public class AssetVersion
    {
        [Key]
        public long Id { get; set; }
        public long AssetId { get; set; }
        public Asset Asset { get; set; }
        public long Version { get; set; }
        public string Url { get; set; }
    }
}
