using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace origami.Domain.Entities
{
    [Table("users")]
    public class User
    {
        [Key]
        public long UserId { get; set; }
        public string Username { get; set; }
        public string Description { get; set; } = "Hi! I'm a newgen";
        //1 true 0 false
        public int IsAdmin { get; set; }
        public DateTime JoinDate { get; set; }
        public string Password { get; set; }
        //male=0, female = 1
        public int Gender { get; set; }
        //1 true 0 false
        public int IsBanned { get; set; }
        public string? InJobId { get; set; }
        public long Robux { get; set; }
        //0 offline 1 online
        public int Status { get; set; }
        public int DarkMode { get; set; }
        public long LegacyUserId { get; set; }
    }
}
