using System;
using System.IO;
using domino;

GamePull game_pull = new GamePull();
Controller controller = new Controller(game_pull);

try
{
    //controller.start_match(bots_only: true, single_round: false);
    controller.compare_bots(100);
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