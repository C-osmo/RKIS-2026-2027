using System;

Console.WriteLine("Работу выполнили Деркач и Остапенко");
Console.WriteLine("Введите вашу фамилию");
string lastName = Console.ReadLine();
Console.WriteLine("Введите ваше имя");
string firstName = Console.ReadLine();
Console.WriteLine("Введите год рождения");
int year = int.Parse(Console.ReadLine());

Profile userProfile = new Profile(firstName, lastName, year);
TodoList taskList = new TodoList();

void ShowHelp()
{
    Console.WriteLine("     help — список команд");
    Console.WriteLine("     profile — данные пользователя");
    Console.WriteLine("     add \"задача\" — добавить задачу");
    Console.WriteLine("     view — показать задачи (флаги: -i, -s, -d, -a)");
    Console.WriteLine("     read < idx > — показать полный текст задачи");
    Console.WriteLine("     exit — выход");
    Console.WriteLine("     done < idx > — отмечает задачу выполненной");
    Console.WriteLine("     update < idx > \"new_text\" обновляет текст задачи");
    Console.WriteLine("     delete < idx > — удаление задачи");
}

while (true)
{
    Console.Write("Введите команду: ");
    string input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) continue;

    string[] parts = input.Split(' ', 3);
    string command = parts[0].ToLower();

    switch (command)
    {
        case "help": ShowHelp(); break;

        case "profile": Console.WriteLine(userProfile.GetInfo()); break;

        case "add":
            if (parts.Length < 2) { Console.WriteLine("Ошибка: укажите текст."); break; }
            string rawText = input.Substring(4).Trim('"');
            if (string.IsNullOrWhiteSpace(rawText)) break;
            taskList.Add(new TodoItem(rawText));
            Console.WriteLine("Задача добавлена.");
            break;

        case "view":
            
            bool showIndex = input.Contains("-i") || input.Contains("-a");
            bool showStatus = input.Contains("-s") || input.Contains("-a");
            bool showDate = input.Contains("-d") || input.Contains("-a");
            taskList.View(showIndex, showStatus, showDate);
            break;

        case "read":
            if (parts.Length >= 2 && int.TryParse(parts[1], out int readIdx))
            {
                TodoItem item = taskList.GetItem(readIdx);
                if (item != null) Console.WriteLine(item.GetFullInfo());
                else Console.WriteLine("Задача не найдена.");
            }
            else Console.WriteLine("Неверный индекс.");
            break;

        case "done":
            if (parts.Length >= 2 && int.TryParse(parts[1], out int doneIdx))
            {
                TodoItem item = taskList.GetItem(doneIdx);
                if (item != null) { item.MarkDone(); Console.WriteLine("Выполнено."); }
                else Console.WriteLine("Задача не найдена.");
            }
            else Console.WriteLine("Неверный индекс.");
            break;

        case "update":
            if (parts.Length >= 3 && int.TryParse(parts[1], out int updateIdx))
            {
                TodoItem item = taskList.GetItem(updateIdx);
                if (item != null) { item.UpdateText(parts[2].Trim('"')); Console.WriteLine("Обновлено."); }
                else Console.WriteLine("Задача не найдена.");
            }
            else Console.WriteLine("Неверный ввод. Формат: update <idx> \"text\"");
            break;

        case "delete":
            if (parts.Length >= 2 && int.TryParse(parts[1], out int delIdx))
                taskList.Delete(delIdx);
            else Console.WriteLine("Неверный индекс.");
            break;

        case "exit":
            Console.WriteLine("Завершение программы...");
            return;

        default:
            Console.WriteLine("Неизвестная команда. Введите help.");
            break;
    }
}