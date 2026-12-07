using System;

public class DoneCommand : ICommand
{
    public TodoList TodoList { get; set; }
    public int Index { get; set; }

    public void Execute()
    {
        TodoItem item = TodoList.GetItem(Index);
        if (item != null)
        {
            item.MarkDone();
            Console.WriteLine("Задача отмечена выполненной.");
        }
        else
        {
            Console.WriteLine("Задача не найдена.");
        }
    }
}