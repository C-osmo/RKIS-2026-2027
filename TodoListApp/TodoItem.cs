using System;
public enum TodoStatus
{
    NotStarted,
    InProgress,
    Completed, 
    Postponed, 
    Failed      
}
public class TodoItem
{
    public string Text { get; set; }
    public bool IsDone { get; set; }
    public DateTime LastUpdate { get; set; }
    public TodoStatus Status { get; set; }
    public TodoItem(string text)
    {
        Text = text;
        IsDone = false;
        LastUpdate = DateTime.Now;
    }

    public void MarkDone()
    {
        IsDone = true;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string GetShortInfo()
    {

        string oneLine = Text.Replace("\r", "").Replace("\n", " ").Trim();
        if (oneLine.Length > 30) oneLine = oneLine.Substring(0, 30) + "...";

        string status = IsDone ? "выполнена" : "не выполнена";
        return $"{oneLine} | {status} | {LastUpdate:dd.MM.yyyy HH:mm}";
    }

    public string GetFullInfo() => $"{Text}\nСтатус: {(IsDone ? "выполнена" : "не выполнена")}\nДата изменения: {LastUpdate}";

}