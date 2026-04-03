using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthApi.Models;

public class ChatRoomMember
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("ChatRoom")]
    public int ChatRoomId { get; set; }
    public ChatRoom ChatRoom { get; set; }

    [ForeignKey("User")]
    public int UserId { get; set; }
    public User User { get; set; }

    public string Role { get; set; } = "Member";

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}