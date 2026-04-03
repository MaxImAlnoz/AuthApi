using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthApi.Models;

public class ChatRoom
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    public string Type { get; set; }

    [ForeignKey("Movie")]
    public int? MovieId { get; set; }
    public Movie? Movie { get; set; }

    [ForeignKey("CreatedBy")]
    public int CreatedByUserId { get; set; }
    public User CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}