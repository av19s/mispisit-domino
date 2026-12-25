using System;
using System.IO;
using domino;
using System.Collections.Generic;

GamePull game_pull = new GamePull();
Controller controller = new Controller(game_pull);

try
{
    var players = new List<Player>
    {
        new Bot(controller, "Бот 1", difficulty: 0),
        new Bot(controller, "Бот 2", difficulty: 1),
        new Bot(controller, "Бот 3", difficulty: 1)
    };

    controller.start_game(players, single_round: false);
}

catch (EndOfStreamException)
{
    Console.WriteLine("\nВвод завершён. Выход из игры.");
}

if (!Console.IsInputRedirected)
{
    Console.WriteLine("\nНажмите любую клавишу для выхода...");
    Console.ReadKey();
}