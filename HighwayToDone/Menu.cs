namespace HighwayToDone
{
    // Visar menyn, frågar användaren och skriver ut resultatet
    public class Menu
    {
        private TaskManager taskManager;

        public Menu(TaskManager taskManager)
        {
            this.taskManager = taskManager;
        }

        // Visar menyn tills användaren avslutar
        public void Run()
        {
            bool running = true;
            while (running)
            {
                PrintMenu();
                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;
                    case "2":
                        PrintTasks(taskManager.SortByPriority());
                        break;
                    case "3":
                        PrintTasks(taskManager.SortByDeadline());
                        break;
                    case "4":
                        EditTask();
                        break;
                    case "5":
                        RemoveTask();
                        break;
                    case "6":
                        MarkTaskAsDone();
                        break;
                    case "7":
                        PrintTasks(taskManager.GetTasks(true));
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Hej då!");
                        break;
                    default:
                        Console.WriteLine("Det valet finns inte. Välj en siffra i menyn.");
                        break;
                }
            }
        }

        private void PrintMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== HIGHWAY TO DONE ===");
            Console.WriteLine("1. Lägg till uppgift");
            Console.WriteLine("2. Visa uppgifter, viktigast först");
            Console.WriteLine("3. Visa uppgifter, närmaste datum först");
            Console.WriteLine("4. Ändra uppgift");
            Console.WriteLine("5. Ta bort uppgift");
            Console.WriteLine("6. Bocka av uppgift");
            Console.WriteLine("7. Visa klara uppgifter");
            Console.WriteLine("0. Avsluta");
            Console.Write("Välj: ");
        }

        // US1: frågar om allt som behövs och lägger till uppgiften
        private void AddTask()
        {
            TodoTask task = new TodoTask();
            task.Title = ReadTitle();
            task.Priority = ReadPriority();
            task.Category = ReadCategory();

            Console.Write("Anteckning (Enter för ingen): ");
            task.Note = Console.ReadLine() ?? "";

            Console.Write("Sista datum, ÅÅÅÅ-MM-DD (Enter för inget): ");
            string input = Console.ReadLine() ?? "";
            if (input != "")
            {
                task.Deadline = ReadDate(input);
            }

            taskManager.AddTask(task);
            Console.WriteLine($"Uppgift {task.Id} är tillagd.");
        }

        // US2: ändrar en uppgift, Enter behåller det gamla värdet
        private void EditTask()
        {
            TodoTask? task = ReadTask();
            if (task == null)
            {
                return;
            }

            Console.WriteLine("Tryck Enter för att behålla det gamla värdet.");

            Console.Write($"Titel ({task.Title}): ");
            string input = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(input))
            {
                task.Title = input;
            }

            Console.Write($"Ändra prioritet ({GetPriorityText(task.Priority)})? (j/n): ");
            if (IsYes())
            {
                task.Priority = ReadPriority();
            }

            Console.Write($"Ändra kategori ({GetCategoryText(task.Category)})? (j/n): ");
            if (IsYes())
            {
                task.Category = ReadCategory();
            }

            Console.Write($"Anteckning ({task.Note}), - tar bort: ");
            input = Console.ReadLine() ?? "";
            if (input == "-")
            {
                task.Note = "";
            }
            else if (input != "")
            {
                task.Note = input;
            }

            Console.Write($"Sista datum ({GetDeadlineText(task)}), - tar bort: ");
            input = Console.ReadLine() ?? "";
            if (input == "-")
            {
                task.Deadline = null;
            }
            else if (input != "")
            {
                task.Deadline = ReadDate(input);
            }

            Console.WriteLine($"Uppgift {task.Id} är ändrad.");
        }

        // US2: frågar innan uppgiften tas bort
        private void RemoveTask()
        {
            TodoTask? task = ReadTask();
            if (task == null)
            {
                return;
            }

            Console.Write($"Vill du ta bort \"{task.Title}\"? (j/n): ");
            if (IsYes())
            {
                taskManager.RemoveTask(task.Id);
                Console.WriteLine("Uppgiften är borttagen.");
            }
            else
            {
                Console.WriteLine("Inget togs bort.");
            }
        }

        // US3: bockar av en uppgift
        private void MarkTaskAsDone()
        {
            TodoTask? task = ReadTask();
            if (task == null)
            {
                return;
            }

            task.MarkAsDone();
            Console.WriteLine($"\"{task.Title}\" är klar. Rock on!");
        }

        // Skriver ut uppgifterna i kolumner
        private void PrintTasks(List<TodoTask> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Det finns inga uppgifter att visa.");
                return;
            }

            Console.WriteLine($"{"Nr",-4}{"Titel",-30}{"Prioritet",-11}{"Kategori",-10}{"Datum",-12}Anteckning");
            foreach (TodoTask task in tasks)
            {
                string priority = GetPriorityText(task.Priority);
                string category = GetCategoryText(task.Category);
                string deadline = GetDeadlineText(task);
                Console.WriteLine($"{task.Id,-4}{task.Title,-30}{priority,-11}{category,-10}{deadline,-12}{task.Note}");
            }
        }

        // Frågar efter ett nummer, null om uppgiften inte finns
        private TodoTask? ReadTask()
        {
            Console.Write("Uppgiftens nummer: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Skriv ett heltal.");
                return null;
            }

            TodoTask? task = taskManager.FindTask(id);
            if (task == null)
            {
                Console.WriteLine($"Uppgift {id} finns inte.");
            }
            return task;
        }

        // Frågar tills titeln inte är tom
        private string ReadTitle()
        {
            Console.Write("Titel: ");
            string title = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(title))
            {
                Console.Write("Titeln får inte vara tom, försök igen: ");
                title = Console.ReadLine() ?? "";
            }
            return title;
        }

        private Priority ReadPriority()
        {
            int number = ReadNumber("Prioritet, 1 = låg, 2 = medel, 3 = hög: ", 3);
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

        private Category ReadCategory()
        {
            int number = ReadNumber("Kategori, 1 = biljett, 2 = resa, 3 = hotell, 4 = jobb, 5 = övrigt: ", 5);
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

        // Frågar tills svaret är ett tal mellan 1 och max
        private int ReadNumber(string question, int max)
        {
            Console.Write(question);
            int number;
            while (!int.TryParse(Console.ReadLine(), out number) || number < 1 || number > max)
            {
                Console.Write($"Skriv ett tal mellan 1 och {max}: ");
            }
            return number;
        }

        // Gör om texten till ett datum, frågar igen om datumet inte finns
        private DateTime ReadDate(string input)
        {
            DateTime date;
            while (!DateTime.TryParse(input, out date))
            {
                Console.Write("Datumet finns inte, skriv ÅÅÅÅ-MM-DD: ");
                input = Console.ReadLine() ?? "";
            }
            return date;
        }

        // Svarar true om användaren skriver j
        private bool IsYes()
        {
            string answer = Console.ReadLine() ?? "";
            return answer.Trim().ToLower() == "j";
        }

        private string GetPriorityText(Priority priority)
        {
            switch (priority)
            {
                case Priority.Low:
                    return "låg";
                case Priority.Medium:
                    return "medel";
                default:
                    return "hög";
            }
        }

        private string GetCategoryText(Category category)
        {
            switch (category)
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

        private string GetDeadlineText(TodoTask task)
        {
            if (task.Deadline == null)
            {
                return "inget";
            }
            return $"{task.Deadline:yyyy-MM-dd}";
        }
    }
}
