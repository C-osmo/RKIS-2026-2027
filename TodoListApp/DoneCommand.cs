using System;

public class DoneCommand : ICommand
{
    public TodoList TodoList { get; set; }
    public int Index { get; set; }
    public string FilePath { get; set; }
    public void Execute()
    {
        TodoItem item = TodoList.GetItem(Index);
        if (item != null)
        {
            item.MarkDone();
            FileManager.SaveTodos(TodoList, FilePath);
            Console.WriteLine("Задача отмечена выполненной.");
        }
        else
        {
            Console.WriteLine("Задача не найдена.");
        }
        
    }
}