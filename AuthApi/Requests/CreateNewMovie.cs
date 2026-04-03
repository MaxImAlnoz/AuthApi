using AuthApi.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AuthApi.Requests
{
    public class CreateNewMovie
    {
        public string Name_Movie { get; set; }
        public string Description { get; set; }
        public DateTime Movie_Date { get; set; }
        public int Genre_Id { get; set; }
        
        public double? AverageRate { get; set; }
    }
}
