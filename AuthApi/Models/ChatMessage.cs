using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthApi.Models;

public class ChatMessage
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("ChatRoom")]
    public int ChatRoomId { get; set; }
    public ChatRoom ChatRoom { get; set; }

    [ForeignKey("Sender")]
    public int SenderId { get; set; }
    public User Sender { get; set; }

    public string? TextMessage { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsDeleted { get; set; } = false;
    public bool IsEdited { get; set; } = false;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? EditedAt { get; set; }
}