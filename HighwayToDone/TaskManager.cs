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
