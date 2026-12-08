//using System.Collections.Generic;
//using domino;

//// Создание хранилища игр и контроллера
//GamePull game_pull = new GamePull();

//Controller controller = new Controller(game_pull);

//// Создание игроков
//Player player_1 = new Player(controller, "Матвей");
//Player player_2 = new Player(controller, "Артём");
//Player player_3 = new Player(controller, "Юра");
//Player player_4 = new Player(controller, "Андрей");

//// Запуск игры
//controller.start_game(new List<Player>
//{
//    player_1,
//    player_2,
//    player_3,
//    player_4
//});

//Console.WriteLine("\nНажмите любую клавишу для завершения...");
//Console.ReadKey();

using System.Collections.Generic;
using domino;

GamePull game_pull = new GamePull();
Controller controller = new Controller(game_pull);

Bot bot_1 = new Bot(controller, "Бот 1");
Bot bot_2 = new Bot(controller, "Бот 2");

controller.start_game(
    new List<Player> { bot_1, bot_2 },
    single_round: true
);

Console.WriteLine("\nНажмите любую клавишу для завершения...");
Console.ReadKey();