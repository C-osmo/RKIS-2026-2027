using System;

public class TodoList
{
    private TodoItem[] _items = new TodoItem[2];
    private int _count = 0;
    public int Count => _count;
    public void Add(TodoItem item)
    {
        if (_count >= _items.Length)
            _items = IncreaseArray(_items, item);
        else
            _items[_count] = item;

        _count++;
    }

    public void Delete(int index)
    {
        int i = index - 1;
        if (i < 0 || i >= _count) { Console.WriteLine("Задачи нет."); return; }

        for (int j = i; j < _count - 1; j++)
            _items[j] = _items[j + 1];

        _count--;
        _items[_count] = null;
        Console.WriteLine("Задача удалена.");
    }

    public TodoItem GetItem(int index)
    {
        int i = index - 1;
        return (i >= 0 && i < _count) ? _items[i] : null;
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (_count == 0) { Console.WriteLine("Список задач пуст."); return; }

        string header = (showIndex ? "№  " : "") + "Задача".PadRight(35) +
                        (showDone ? "Статус".PadRight(15) : "") +
                        (showDate ? "Дата изменения" : "");

        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        for (int i = 0; i < _count; i++)
        {
            var t = _items[i];
            string shortText = t.Text.Replace("\r", "").Replace("\n", " ").Trim();
            if (shortText.Length > 30) shortText = shortText.Substring(0, 30) + "...";

            string row = (showIndex ? (i + 1).ToString().PadRight(3) : "") +
                         shortText.PadRight(35) +
                         (showDone ? (t.IsDone ? "выполнена" : "не выполнена").PadRight(15) : "") +
                         (showDate ? t.LastUpdate.ToString("dd.MM.yyyy HH:mm") : "");

            Console.WriteLine(row);
        }
    }

    
    private TodoItem[] IncreaseArray(TodoItem[] items, TodoItem item)
    {
        TodoItem[] newArray = new TodoItem[items.Length * 2];
        Array.Copy(items, newArray, items.Length);
        newArray[items.Length] = item;
        return newArray;
    }
}