namespace HighwayToDone
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TaskManager taskManager = new TaskManager();
            Menu menu = new Menu(taskManager);
            menu.Run();
        }
    }
}
