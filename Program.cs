using System;
using System.Collections.Generic;
using System.IO;
using domino;

GamePull game_pull = new GamePull();
Controller controller = new Controller(game_pull);

List<Player> players = new List<Player>();
int bot_number = 1;

try
{
    while (true)
    {
        Console.WriteLine("\n=== ПОДГОТОВКА К ПАРТИИ ===");
        Console.WriteLine($"Участников: {players.Count}/4");

        foreach (Player player in players)
        {
            string player_type = player is Bot bot ? $"бот, уровень {bot.Difficulty}" : "человек";
            Console.WriteLine($"  {player.Name} ({player_type})");
        }

        Console.WriteLine("\n1. Добавить человека");
        Console.WriteLine("2. Добавить бота");
        Console.WriteLine("3. Начать партию");
        Console.WriteLine("0. Выйти");
        Console.Write("Выбери действие: ");

        string choice = read_input();

        switch (choice)
        {
            case "1":
                if (players.Count >= 4)
                {
                    Console.WriteLine("Все четыре места заняты");
                    break;
                }

                Console.Write("Имя игрока: ");
                string name = read_input();

                if (name.Length == 0)
                {
                    Console.WriteLine("Имя не может быть пустым");
                    break;
                }

                players.Add(new Player(controller, name));
                break;

            case "2":
                {
                    if (players.Count >= 4)
                    {
                        Console.WriteLine("Все четыре места заняты");
                        break;
                    }

                    Console.WriteLine("\nУровень бота");
                    Console.WriteLine("0. Простой — выбирает первый допустимый ход");
                    Console.WriteLine("1. Стратегический — оценивает свои будущие ходы");
                    Console.WriteLine("2. Блокирующий — оценивает возможные ответы соперника");

                    int difficulty;

                    while (true)
                    {
                        Console.Write("Выбери уровень от 0 до 2: ");

                        if (int.TryParse(read_input(), out difficulty) &&
                            difficulty >= 0 && difficulty <= 2)
                        {
                            break;
                        }

                        Console.WriteLine("Введи 0, 1 или 2");
                    }

                    players.Add(new Bot(controller, $"Бот {bot_number}", difficulty: difficulty));
                    bot_number++;
                    break;
                }

            case "3":
                if (players.Count < 2)
                {
                    Console.WriteLine("Для начала партии добавь хотя бы двух участников");
                    break;
                }

                controller.start_game(players, single_round: false);

                Console.WriteLine("\n1. Сыграть снова");
                Console.WriteLine("0. Выйти");

                string replay_choice;

                do
                {
                    Console.Write("Выбери 1 или 0: ");
                    replay_choice = read_input();
                }
                while (replay_choice != "1" && replay_choice != "0");

                if (replay_choice == "0")
                {
                    return;
                }

                players.Clear();
                bot_number = 1;
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Введи номер действия от 0 до 3");
                break;
        }
    }
}
catch (EndOfStreamException)
{
    Console.WriteLine("\nВвод завершён. Выход из игры");
}

static string read_input()
{
    return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
}