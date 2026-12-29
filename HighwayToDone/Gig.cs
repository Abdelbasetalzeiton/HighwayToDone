namespace HighwayToDone
{
    // En spelning som Pärsson vill gå på
    public class Gig
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Time { get; set; } = "";
        public string Band { get; set; } = "";
        public string Venue { get; set; } = "";  // Spelstället
        public string City { get; set; } = "";
        public decimal Price { get; set; }
    }
}
