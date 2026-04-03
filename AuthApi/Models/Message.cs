using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuthApi.Models
{
    public class Message
    {
        [Key] public int Id { get; set; }
        [Required] public string TextMessage { get; set; }
        [ForeignKey]


    }
}
