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

        // Старт игры с заданными игроками
        public Game start_game(List<Player> players, bool single_round = false)
        {
            Game game = create_game();

            foreach (Player player in players)
            {
                game.add_player(player);
            }

            Referee referee = new Referee();
            GameObserver observer = new GameObserver();
            game.BonePlayed += observer.OnBonePlayed;

            game.run_game(referee, single_round);

            return game;
        }

        // Старт игры с ботами
        public Game start_match(bool bots_only, bool single_round = true)
        {
            Player first_player = bots_only
                ? new Bot(this, "Простой бот", difficulty: 0)
                : new Player(this, "Артём");

            Bot second_player = new Bot(this, "Бот со стратегией", difficulty: 1);

            return start_game(
                new List<Player> { first_player, second_player },
                single_round: bots_only && single_round
            );
        }
    }
}