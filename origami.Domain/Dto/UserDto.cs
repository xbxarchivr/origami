using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace origami.Domain.Dto
{
    public class UserDto
    {
        public long UserId { get; set; }
        public string Username { get; set; }
        public string Description { get; set; }
        //1 true 0 false
        public bool IsAdmin { get; set; }
        public DateTime JoinDate { get; set; }
        //1 true 0 false
        public bool IsBanned { get; set; }
        public string? InJobId { get; set; }
        public int Robux { get; set; }
        //0 offline 1 online
        public int Status { get; set; }
    }
}
