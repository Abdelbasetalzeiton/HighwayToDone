namespace HighwayToDone
{
    // Hur viktig uppgiften är
    public enum Priority { Low, Medium, High }

    // Vilken sorts uppgift det är
    public enum Category { Ticket, Travel, Hotel, Work, Other }

    // En uppgift i att göra-listan
    public class TodoTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public Priority Priority { get; set; }
        public Category Category { get; set; }
        public string Note { get; set; } = "";
        public DateTime? Deadline { get; set; }  // null = inget datum
        public bool IsDone { get; set; }
        public int GigId { get; set; }           // 0 = ingen spelning

        // Bockar av uppgiften
        public void MarkAsDone()
        {
            IsDone = true;
        }
    }
}