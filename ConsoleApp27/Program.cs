using System;


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Запуск компьютера через Фасад ---");

        ComputerFacade computer = new ComputerFacade();
        computer.Start();

        Console.WriteLine("--- Компьютер успешно запущен ---");
    }
}