using System;
using System.Collections.Generic;
using System.IO;
using domino;

GamePull game_pull = new GamePull();
Controller controller = new Controller(game_pull);

bool test_bots = false;

Player first_player = test_bots
    ? new Bot(controller, "Бот 1")
    : new Player(controller, "Артём");

Bot second_player = new Bot(controller, "Бот 2");

try
{
    controller.start_game(
        new List<Player> { first_player, second_player },
        single_round: test_bots
    );
}
catch (EndOfStreamException)
{
    Console.WriteLine("\nВвод завершён. Выход из игры");
}