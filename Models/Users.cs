using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace origami.Models
{
    [Table("users")]
    public class User
    {
        [Key]
        public long UserId { get; set; }
        public string Username { get; set; }
        public string Description { get; set; }
        // 1 = true, 0 = false
        public int IsAdmin { get; set; }
        public DateTime JoinDate { get; set; }
        public string Password { get; set; }
        // Male = 0, Female = 1
        public int Gender { get; set; }
        public string ROBLOSECURITY { get; set; }
        // 1 = true, 0 = false
        public int IsBanned { get; set; }
        public string BodyColors { get; set; }
        public string Scales { get; set; }
        public string PreferedType { get; set; }
        public string InJobId { get; set; }
        public int Robux { get; set; }
        // 0 = Offline, 1 = Online
        public int Status { get; set; }
    }
}
