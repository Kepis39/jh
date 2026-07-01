using ConsoleApp1;

Console.Write("Введите IP сервера (колеса): ");
string ip = Console.ReadLine()!;

UdpRemoteClient client = new UdpRemoteClient(ip, 8888);

while (true)
{
    Console.WriteLine("\n--- Управление колесом ---");
    Console.WriteLine("1 - Старт");
    Console.WriteLine("2 - Стоп");
    Console.WriteLine("3 - Изменить скорость");
    Console.WriteLine("4 - Изменить угол");
    Console.WriteLine("5 - Статус");
    Console.WriteLine("0 - Выход");
    Console.Write("Выбор: ");

    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) continue;

    char key = input[0];

    switch (key)
    {
        case '1': client.Start(); break;
        case '2': client.Stop(); break;
        case '3':
            Console.Write("Скорость: ");
            client.SetSpeed(double.Parse(Console.ReadLine()!));
            break;
        case '4':
            Console.Write("Угол шага: ");
            client.SetAngle(double.Parse(Console.ReadLine()!));
            break;
        case '5': client.GetStatus(); break;
        case '0': client.Dispose(); return;
        default: Console.WriteLine("Неверная команда"); break;
    }
}

