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

        // Skriver ut spelningen som en rad med raka kolumner
        public override string ToString()
        {
            return $"{Id,3}. {Date:yyyy-MM-dd} {Time,-5}  {Band,-24} {Venue,-22} {City,-12} {Price,5} kr";
        }
    }
}
