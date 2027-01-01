namespace HighwayToDone
{
    // Visar menyn och skriver ut det som händer
    public class Menu
    {
        private TaskManager taskManager = new TaskManager();
        private FileHandler fileHandler = new FileHandler();
        private InputReader inputReader = new InputReader();

        // Startar programmet och visar menyn tills man avslutar
        public void Run()
        {
            Console.WriteLine("Välkommen till Highway to Done!");
            LoadTasks();

            bool running = true;
            while (running)
            {
                ShowMenu();
                int choice = inputReader.ReadNumber("Välj: ", 0, 4);
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddTask();
                        break;
                    case 2:
                        ShowTasks(taskManager.SortByPriority());
                        break;
                    case 3:
                        ShowTasks(taskManager.SortByDeadline());
                        break;
                    case 4:
                        ShowTasks(taskManager.GetTasks(true));
                        break;
                    case 0:
                        running = false;
                        break;
                }
            }

            Console.WriteLine("Hej då!");
        }

        private void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("--- HIGHWAY TO DONE ---");
            Console.WriteLine("1. Lägg till uppgift");
            Console.WriteLine("2. Visa uppgifter, viktigast först");
            Console.WriteLine("3. Visa uppgifter, närmaste datum först");
            Console.WriteLine("4. Visa klara uppgifter");
            Console.WriteLine("0. Avsluta");
        }

        // Hämtar uppgifterna från filen när programmet startar
        private void LoadTasks()
        {
            taskManager.SetTasks(fileHandler.LoadTasks());
            ShowFileMessage();
        }

        // Sparar direkt när något har ändrats
        private void SaveTasks()
        {
            fileHandler.SaveTasks(taskManager.GetAllTasks());
            ShowFileMessage();
        }

        // Skriver bara ut något om det blev fel med filen
        private void ShowFileMessage()
        {
            if (fileHandler.Message != "")
            {
                Console.WriteLine(fileHandler.Message);
            }
        }

        // Frågar om allt som behövs och lägger till uppgiften
        private void AddTask()
        {
            TodoTask task = new TodoTask();
            task.Title = inputReader.ReadText("Titel: ");
            task.Priority = ReadPriority();
            task.Category = ReadCategory();
            task.Note = inputReader.ReadOptionalText("Anteckning (Enter för att hoppa över): ");
            task.Deadline = inputReader.ReadOptionalDate("Sista datum, till exempel 2027-01-15 (Enter för att hoppa över): ");

            taskManager.AddTask(task);
            SaveTasks();
            Console.WriteLine($"Uppgift {task.Id} är tillagd.");
        }

        // Skriver ut en lista med uppgifter
        private void ShowTasks(List<TodoTask> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Det finns inga uppgifter att visa.");
                return;
            }

            foreach (TodoTask task in tasks)
            {
                Console.WriteLine(task);
            }
        }

        // Gör om siffran man skriver till en prioritet
        private Priority ReadPriority()
        {
            int number = inputReader.ReadNumber("Prioritet (1 = låg, 2 = medel, 3 = hög): ", 1, 3);

            switch (number)
            {
                case 1:
                    return Priority.Low;
                case 2:
                    return Priority.Medium;
                default:
                    return Priority.High;
            }
        }

        // Gör om siffran man skriver till en kategori
        private Category ReadCategory()
        {
            int number = inputReader.ReadNumber("Kategori (1 = biljett, 2 = resa, 3 = hotell, 4 = jobb, 5 = övrigt): ", 1, 5);

            switch (number)
            {
                case 1:
                    return Category.Ticket;
                case 2:
                    return Category.Travel;
                case 3:
                    return Category.Hotel;
                case 4:
                    return Category.Work;
                default:
                    return Category.Other;
            }
        }
    }
}