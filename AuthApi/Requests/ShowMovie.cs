namespace AuthApi.Requests
{
    public class ShowMovie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public double Rating { get; set; }
        public string Genre { get; set; }
    }
}
