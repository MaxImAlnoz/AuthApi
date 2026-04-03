using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AuthApi.Models
{
    public class Genre
    {
        [Key]
        public int Id_Genre { get; set; }
        public string Name { get; set; }

        [JsonIgnore]
        public List<Movie> Movie { get; set; } = new();
    }
}
