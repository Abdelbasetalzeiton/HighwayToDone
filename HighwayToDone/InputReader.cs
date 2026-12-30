namespace HighwayToDone
{
    // Läser det man skriver och frågar igen om det blir fel
    public class InputReader
    {
        // Text som inte får vara tom
        public string ReadText(string question)
        {
            string input = ReadOptionalText(question);

            while (input == "")
            {
                Console.WriteLine("Du måste skriva något.");
                input = ReadOptionalText(question);
            }

            return input;
        }

        // Text som får vara tom
        public string ReadOptionalText(string question)
        {
            while (true)
            {
                Console.Write(question);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    return "";
                }

                // Semikolon delar upp raderna i filen, så det får inte vara med
                if (!input.Contains(';'))
                {
                    return input.Trim();
                }

                Console.WriteLine("Du kan inte använda semikolon.");
            }
        }

        // Heltal mellan min och max
        public int ReadNumber(string question, int min, int max)
        {
            while (true)
            {
                string input = ReadText(question);

                if (int.TryParse(input, out int number) && number >= min && number <= max)
                {
                    return number;
                }

                Console.WriteLine($"Skriv ett heltal mellan {min} och {max}.");
            }
        }

        // Datum som måste fyllas i
        public DateTime ReadDate(string question)
        {
            DateTime? date = ReadOptionalDate(question);

            while (date == null)
            {
                Console.WriteLine("Du måste skriva ett datum.");
                date = ReadOptionalDate(question);
            }

            return date.Value;
        }

        // Datum som man kan hoppa över, ger null om man bara trycker Enter
        public DateTime? ReadOptionalDate(string question)
        {
            while (true)
            {
                string input = ReadOptionalText(question);

                if (input == "")
                {
                    return null;
                }

                if (DateTime.TryParse(input, out DateTime date))
                {
                    return date.Date;
                }

                Console.WriteLine("Datumet finns inte. Skriv till exempel 2027-01-15.");
            }
        }

        // Ja eller nej, ger true om svaret är ja
        public bool ReadYesNo(string question)
        {
            while (true)
            {
                string input = ReadText(question + " (j/n): ").ToLower();

                if (input == "j")
                {
                    return true;
                }
                if (input == "n")
                {
                    return false;
                }

                Console.WriteLine("Skriv j eller n.");
            }
        }
    }
}