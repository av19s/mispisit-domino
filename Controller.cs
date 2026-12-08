using System;
using System.Collections.Generic;

namespace domino
{
    public class Controller
    {
        private readonly GamePull _game_pull;

        public Controller(GamePull game_pull)
        {
            _game_pull = game_pull;
        }

        public Game create_game()
        {
            return _game_pull.create_game();
        }

        public Game start_game(List<Player> players, bool single_round = false)
        {
            // Проверяем количество игроков
            if (players == null || players.Count < 2 || players.Count > 4)
            {
                throw new ArgumentException(
                    "Количество игроков должно быть от 2 до 4"
                );
            }

            // Проверяем уникальность игроков
            HashSet<Player> unique_players = new HashSet<Player>();

            foreach (Player player in players)
            {
                if (player == null || !unique_players.Add(player))
                {
                    throw new ArgumentException(
                        "Игроки должны существовать и не повторяться"
                    );
                }
            }

            // Создаём игру, колоду и рефери
            Game game = create_game();

            TKoloda koloda = new TKoloda();
            Referee referee = new Referee();

            // Подключаем наблюдателя
            GameObserver observer = new GameObserver();

            game.BonePlayed += observer.OnBonePlayed;

            // Запускаем полный игровой цикл
            game.run_game(players, koloda, referee, single_round);

            return game;
        }
    }
}