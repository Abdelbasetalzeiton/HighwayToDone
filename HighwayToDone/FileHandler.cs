namespace HighwayToDone
{
    // Sparar och läser uppgifter och spelningar i textfiler
    public class FileHandler
    {
        private string taskPath = "tasks.csv";
        private string gigPath = "rock_calendar.csv";
        private string taskHeader = "Id;Titel;Prioritet;Kategori;Anteckning;Datum;Klar;SpelningId";
        private string gigHeader = "Id;Datum;Tid;Band;Spelställe;Stad;Pris";

        // Säger vad som gick fel, tom om allt gick bra
        public string Message { get; private set; } = "";

        // Sparar alla uppgifter, en rad per uppgift
        public void SaveTasks(List<TodoTask> tasks)
        {
            string[] lines = new string[tasks.Count + 1];
            lines[0] = taskHeader;
            for (int i = 0; i < tasks.Count; i++)
            {
                TodoTask task = tasks[i];
                string title = RemoveSemicolon(task.Title);
                string note = RemoveSemicolon(task.Note);
                lines[i + 1] = $"{task.Id};{title};{task.Priority};{task.Category};{note};{task.Deadline:yyyy-MM-dd};{task.IsDone};{task.GigId}";
            }
            WriteFile(taskPath, lines);
        }

        // Läser in alla uppgifter, tom lista om filen saknas
        public List<TodoTask> LoadTasks()
        {
            List<TodoTask> tasks = new List<TodoTask>();
            string[] lines = ReadFile(taskPath);
            int badRows = 0;
            foreach (string line in lines)
            {
                // Hoppar över rubriken och tomma rader
                if (line != taskHeader && line != "")
                {
                    TodoTask? task = CreateTask(line);
                    if (task == null)
                    {
                        badRows++;
                    }
                    else
                    {
                        tasks.Add(task);
                    }
                }
            }
            CheckBadRows(taskPath, badRows);
            return tasks;
        }

        // Sparar alla spelningar, en rad per spelning
        public void SaveGigs(List<Gig> gigs)
        {
            string[] lines = new string[gigs.Count + 1];
            lines[0] = gigHeader;
            for (int i = 0; i < gigs.Count; i++)
            {
                Gig gig = gigs[i];
                string time = RemoveSemicolon(gig.Time);
                string band = RemoveSemicolon(gig.Band);
                string venue = RemoveSemicolon(gig.Venue);
                string city = RemoveSemicolon(gig.City);
                lines[i + 1] = $"{gig.Id};{gig.Date:yyyy-MM-dd};{time};{band};{venue};{city};{gig.Price}";
            }
            WriteFile(gigPath, lines);
        }

        // Läser in alla spelningar, tom lista om filen saknas
        public List<Gig> LoadGigs()
        {
            List<Gig> gigs = new List<Gig>();
            string[] lines = ReadFile(gigPath);
            int badRows = 0;
            foreach (string line in lines)
            {
                // Hoppar över rubriken och tomma rader
                if (line != gigHeader && line != "")
                {
                    Gig? gig = CreateGig(line);
                    if (gig == null)
                    {
                        badRows++;
                    }
                    else
                    {
                        gigs.Add(gig);
                    }
                }
            }
            CheckBadRows(gigPath, badRows);
            return gigs;
        }

        // Gör om en rad till en uppgift, null om raden är trasig
        private TodoTask? CreateTask(string line)
        {
            string[] parts = line.Split(';');
            if (parts.Length != 8)
            {
                return null;
            }

            bool idOk = int.TryParse(parts[0], out int id);
            bool gigIdOk = int.TryParse(parts[7], out int gigId);
            if (!idOk || !gigIdOk)
            {
                return null;
            }

            TodoTask task = new TodoTask();
            task.Id = id;
            task.Title = parts[1];
            task.Priority = GetPriority(parts[2]);
            task.Category = GetCategory(parts[3]);
            task.Note = parts[4];
            // Uppgiften får vara utan datum
            if (DateTime.TryParse(parts[5], out DateTime deadline))
            {
                task.Deadline = deadline;
            }
            task.IsDone = parts[6] == "True";
            task.GigId = gigId;
            return task;
        }

        // Gör om en rad till en spelning, null om raden är trasig
        private Gig? CreateGig(string line)
        {
            string[] parts = line.Split(';');
            if (parts.Length != 7)
            {
                return null;
            }

            bool idOk = int.TryParse(parts[0], out int id);
            bool dateOk = DateTime.TryParse(parts[1], out DateTime date);
            bool priceOk = decimal.TryParse(parts[6], out decimal price);
            if (!idOk || !dateOk || !priceOk)
            {
                return null;
            }

            Gig gig = new Gig();
            gig.Id = id;
            gig.Date = date;
            gig.Time = parts[2];
            gig.Band = parts[3];
            gig.Venue = parts[4];
            gig.City = parts[5];
            gig.Price = price;
            return gig;
        }

        // Skriver raderna till filen, filen skapas om den saknas
        private void WriteFile(string path, string[] lines)
        {
            Message = "";
            try
            {
                File.WriteAllLines(path, lines);
            }
            catch (Exception)
            {
                Message = $"Det gick inte att spara {path}. Stäng filen om den är öppen i ett annat program.";
            }
        }

        // Läser alla rader i filen, inga rader om filen saknas
        private string[] ReadFile(string path)
        {
            Message = "";
            try
            {
                return File.ReadAllLines(path);
            }
            catch (FileNotFoundException)
            {
                Message = $"Filen {path} saknas, listan är tom.";
            }
            catch (Exception)
            {
                Message = $"Det gick inte att läsa {path}. Stäng filen om den är öppen i ett annat program och starta om.";
            }
            return new string[0];
        }

        // Berättar om det fanns trasiga rader
        private void CheckBadRows(string path, int badRows)
        {
            if (badRows > 0)
            {
                Message = $"Trasiga rader i {path} som inte lästes in: {badRows}";
            }
        }

        // Gör om texten i filen till en prioritet
        private Priority GetPriority(string text)
        {
            switch (text)
            {
                case "High":
                    return Priority.High;
                case "Medium":
                    return Priority.Medium;
                default:
                    return Priority.Low;
            }
        }

        // Gör om texten i filen till en kategori
        private Category GetCategory(string text)
        {
            switch (text)
            {
                case "Ticket":
                    return Category.Ticket;
                case "Travel":
                    return Category.Travel;
                case "Hotel":
                    return Category.Hotel;
                case "Work":
                    return Category.Work;
                default:
                    return Category.Other;
            }
        }

        // Semikolon delar upp raden, så det får inte finnas i texten
        private string RemoveSemicolon(string text)
        {
            return text.Replace(";", ",");
        }
    }
}
