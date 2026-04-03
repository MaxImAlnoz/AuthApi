namespace AuthApi.Requests
{
    public class EditMovie
    {
        public int Id_Movie { get; set; }
        public string Name_Movie { get; set; }
        public string Description { get; set; }
        public DateTime Movie_Date { get; set; }
        public int Genre_Id { get; set; }
        public double? AverageRate { get; set; }
    }
}
