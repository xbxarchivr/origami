using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace origami.Domain.Entities
{
    [Table("assets")]
    public class Asset
    {
        [Key]
        public long AssetId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long Creator { get; set; }
        public int Type { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
        public int Approved { get; set; }
        public int Sale { get; set; }
        public long Robux { get; set; }
        public long Visits { get; set; }
        public int MaxPlayers { get; set; }
        public long CurrentVersionId { get; set; } // to-do: do we really need a foreign key for this? also will be really confusing keeping track of versions
        public AssetVersion CurrentVersion { get; set; }
        public List<AssetVersion> Versions { get; set; }
    }
}
