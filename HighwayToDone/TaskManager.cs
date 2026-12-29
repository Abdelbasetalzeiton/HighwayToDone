namespace HighwayToDone
{
    // Håller ordning på alla uppgifter
    public class TaskManager
    {
        private List<TodoTask> tasks = new List<TodoTask>();

        // Lägger till en uppgift och ger den ett nummer
        public void AddTask(TodoTask task)
        {
            task.Id = GetNextId();
            tasks.Add(task);
        }

        // Letar upp en uppgift, null om numret inte finns
        public TodoTask? FindTask(int id)
        {
            foreach (TodoTask task in tasks)
            {
                if (task.Id == id)
                {
                    return task;
                }
            }
            return null;
        }

        // Tar bort en uppgift, false om numret inte finns
        public bool RemoveTask(int id)
        {
            TodoTask? task = FindTask(id);
            if (task == null)
            {
                return false;
            }
            tasks.Remove(task);
            return true;
        }

        // Alla uppgifter, används när vi sparar till fil
        public List<TodoTask> GetAllTasks()
        {
            return tasks;
        }

        // Lägger in uppgifterna från filen, de behåller sina nummer
        public void SetTasks(List<TodoTask> loadedTasks)
        {
            tasks = loadedTasks;
        }

        // Hämtar alla klara eller alla uppgifter som är kvar
        public List<TodoTask> GetTasks(bool isDone)
        {
            List<TodoTask> result = new List<TodoTask>();
            foreach (TodoTask task in tasks)
            {
                if (task.IsDone == isDone)
                {
                    result.Add(task);
                }
            }
            return result;
        }

        // Uppgifter som är kvar, hög prioritet först
        public List<TodoTask> SortByPriority()
        {
            List<TodoTask> result = GetTasks(false);

            for (int i = 0; i < result.Count; i++)
            {
                for (int j = 0; j < result.Count - 1; j++)
                {
                    // Byter plats om nästa uppgift är viktigare
                    if (result[j + 1].Priority > result[j].Priority)
                    {
                        TodoTask temp = result[j];
                        result[j] = result[j + 1];
                        result[j + 1] = temp;
                    }
                }
            }

            return result;
        }

        // Uppgifter som är kvar, närmaste datum först och utan datum sist
        public List<TodoTask> SortByDeadline()
        {
            List<TodoTask> result = GetTasks(false);

            for (int i = 0; i < result.Count; i++)
            {
                for (int j = 0; j < result.Count - 1; j++)
                {
                    // Byter plats om nästa uppgift ska vara före
                    if (IsBefore(result[j + 1], result[j]))
                    {
                        TodoTask temp = result[j];
                        result[j] = result[j + 1];
                        result[j + 1] = temp;
                    }
                }
            }

            return result;
        }

        // Kollar om a ska stå före b
        private bool IsBefore(TodoTask a, TodoTask b)
        {
            if (a.Deadline == null)
            {
                return false;
            }
            if (b.Deadline == null)
            {
                return true;
            }
            return a.Deadline < b.Deadline;
        }

        // Letar efter ett ord i titeln och anteckningen
        public List<TodoTask> Search(string word)
        {
            List<TodoTask> result = new List<TodoTask>();
            string searchWord = word.ToLower();

            foreach (TodoTask task in tasks)
            {
                if (task.Title.ToLower().Contains(searchWord) || task.Note.ToLower().Contains(searchWord))
                {
                    result.Add(task);
                }
            }

            return result;
        }

        // Uppgifter som är kvar i en viss kategori
        public List<TodoTask> FilterByCategory(Category category)
        {
            List<TodoTask> result = new List<TodoTask>();

            foreach (TodoTask task in tasks)
            {
                if (!task.IsDone && task.Category == category)
                {
                    result.Add(task);
                }
            }

            return result;
        }

        // Ändrar en uppgift, false om numret inte finns
        public bool UpdateTask(int id, string title, Priority priority, Category category, string note, DateTime? deadline)
        {
            TodoTask? task = FindTask(id);
            if (task == null)
            {
                return false;
            }

            task.Title = title;
            task.Priority = priority;
            task.Category = category;
            task.Note = note;
            task.Deadline = deadline;
            return true;
        }

        // Uppgifter som går ut inom 7 dagar, försenade är också med
        public List<TodoTask> GetTasksDueSoon()
        {
            List<TodoTask> result = new List<TodoTask>();
            DateTime lastDay = DateTime.Today.AddDays(7);

            // SortByDeadline ger bara de som är kvar, närmaste datum först
            foreach (TodoTask task in SortByDeadline())
            {
                if (task.Deadline != null && task.Deadline <= lastDay)
                {
                    result.Add(task);
                }
            }

            return result;
        }

        // Alla uppgifter till en spelning, även de som är klara
        public List<TodoTask> GetTasksForGig(int gigId)
        {
            List<TodoTask> result = new List<TodoTask>();

            foreach (TodoTask task in tasks)
            {
                if (task.GigId == gigId)
                {
                    result.Add(task);
                }
            }

            return result;
        }

        // En spelning är planerad när den har uppgifter och alla är klara
        public bool IsGigPlanned(int gigId)
        {
            List<TodoTask> gigTasks = GetTasksForGig(gigId);

            foreach (TodoTask task in gigTasks)
            {
                if (!task.IsDone)
                {
                    return false;
                }
            }

            return gigTasks.Count > 0;
        }

        // Tar bort kopplingen när en spelning tas bort, uppgifterna är kvar
        public void RemoveGigFromTasks(int gigId)
        {
            foreach (TodoTask task in GetTasksForGig(gigId))
            {
                task.GigId = 0;
            }
        }

        // Räknar ihop priset på spelningar som har minst en uppgift
        public decimal GetTotalPrice(List<Gig> gigs)
        {
            decimal total = 0;

            foreach (Gig gig in gigs)
            {
                if (GetTasksForGig(gig.Id).Count > 0)
                {
                    total += gig.Price;
                }
            }

            return total;
        }

        // Högsta numret plus ett
        private int GetNextId()
        {
            int highest = 0;
            foreach (TodoTask task in tasks)
            {
                if (task.Id > highest)
                {
                    highest = task.Id;
                }
            }
            return highest + 1;
        }
    }
}