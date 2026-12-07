usinusing System;

public class StatusCommand : ICommand
{
    public TodoList TodoList { get; set; }
    public int Index { get; set; }
    public TodoStatus NewStatus { get; set; }
    public string FilePath { get; set; }

    public void Execute()
    {
        
        TodoList.SetStatus(Index, NewStatus);
        Console.WriteLine($"Статус изменен на {NewStatus}");
        FileManager.SaveTodos(TodoList, FilePath);
    }
}