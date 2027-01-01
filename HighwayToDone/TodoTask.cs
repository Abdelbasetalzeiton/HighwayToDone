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

        // Skriver ut uppgiften som en rad med raka kolumner
        public override string ToString()
        {
            string date = "inget datum";
            if (Deadline != null)
            {
                date = $"{Deadline:yyyy-MM-dd}";
            }

            return $"{Id,3}. {Title,-28} {GetPriorityText(),-6} {GetCategoryText(),-8} {date,-12} {Note}";
        }

        // Prioriteten på svenska
        public string GetPriorityText()
        {
            switch (Priority)
            {
                case Priority.High:
                    return "hög";
                case Priority.Medium:
                    return "medel";
                default:
                    return "låg";
            }
        }

        // Kategorin på svenska
        public string GetCategoryText()
        {
            switch (Category)
            {
                case Category.Ticket:
                    return "biljett";
                case Category.Travel:
                    return "resa";
                case Category.Hotel:
                    return "hotell";
                case Category.Work:
                    return "jobb";
                default:
                    return "övrigt";
            }
        }
    }
}