using System;
using System.Collections.Generic;
using System.IO;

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

        // Сравнение двух ботов в серии матчей
        public void compare_bots(int match_count, int first_difficulty = 0, int second_difficulty = 1)
        {
            if (match_count <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(match_count));
            }

            int simple_wins = 0;
            int strategic_wins = 0;
            int draws = 0;

            TextWriter original_output = Console.Out;

            try
            {
                Console.SetOut(TextWriter.Null);

                for (int i = 0; i < match_count; i++)
                {
                    Bot simple_bot = new Bot(this, $"Бот уровня {first_difficulty}", difficulty: first_difficulty);
                    Bot strategic_bot = new Bot(this, $"Бот уровня {second_difficulty}", difficulty: second_difficulty);

                    List<Player> players = i % 2 == 0
                        ? new List<Player> { simple_bot, strategic_bot }
                        : new List<Player> { strategic_bot, simple_bot };

                    Game game = start_game(players, single_round: false);

                    if (ReferenceEquals(game.Winner, simple_bot))
                    {
                        simple_wins++;
                    }
                    else if (ReferenceEquals(game.Winner, strategic_bot))
                    {
                        strategic_wins++;
                    }
                    else
                    {
                        draws++;
                    }
                }
            }
            finally
            {
                Console.SetOut(original_output);
            }

            Console.WriteLine($"Партий: {match_count}");
            Console.WriteLine($"Победы уровня {first_difficulty}: {simple_wins}");
            Console.WriteLine($"Победы уровня {second_difficulty}: {strategic_wins}");
            Console.WriteLine($"Ничьи: {draws}");
        }
    }
}