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


while (true)
{
    Console.Write("Введите команду: ");
    string input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input)) continue;

    
    ICommand command = CommandParser.Parse(input, taskList, userProfile);

   
    if (command != null)
    {
        command.Execute();
    }
}