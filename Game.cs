using System;
using System.Collections.Generic;

namespace domino
{
    public class Game
    {
        private readonly List<Player> _players = new List<Player>();
        private TChain? _chain;
        //private bool _started;

        public GameStatus Status { get; private set; } = GameStatus.Preparation;

        public int Game_id { get; private set; }
        public Player? Winner { get; private set; }

        // Событие успешного хода
        public event Action<Player, TBone>? BonePlayed;

        public Game(int game_id)
        {
            Game_id = game_id;
        }

        public void add_player(Player player)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            if (Status != GameStatus.Preparation)
            {
                throw new InvalidOperationException("Партия уже началась");
            }

            if (_players.Count >= 4)
            {
                throw new InvalidOperationException(
                    "В партии может быть не больше четырёх игроков"
                );
            }

            if (_players.Contains(player))
            {
                throw new ArgumentException("Этот игрок уже добавлен", nameof(player));
            }

            _players.Add(player);

            string player_type = player is Bot ? "бот" : "человек";
            Console.WriteLine($"Добавлен игрок {player.Name} ({player_type})");
        }

        public bool IsTableEmpty
        {
            get { return _chain == null; }
        }

        public int? GetLeftEnd()
        {
            return _chain?.GetLeftEnd();
        }

        public int? GetRightEnd()
        {
            return _chain?.GetRightEnd();
        }

        // Сыгранные кости для второго уровня стратегии
        internal TBone[] GetPlayedBones()
        {
            return _chain?.GetPlayedBones() ?? Array.Empty<TBone>();
        }

        // Количество костей у противника в партии на двоих
        internal int? GetOpponentBoneCount(Player player)
        {
            if (_players.Count != 2)
            {
                return null;
            }

            if (ReferenceEquals(_players[0], player))
            {
                return _players[1].BoneCount;
            }

            if (ReferenceEquals(_players[1], player))
            {
                return _players[0].BoneCount;
            }

            return null;
        }

        internal void run_game(Referee referee, bool single_round = false)
        {
            if (referee == null)
            {
                throw new ArgumentNullException(nameof(referee));
            }

            if (Status != GameStatus.Preparation)
            {
                throw new InvalidOperationException("Игра уже запущена");
            }

            if (_players.Count < 2)
            {
                throw new InvalidOperationException(
                    "Для начала партии нужны хотя бы два игрока"
                );
            }

            // Подготовка к игре
            TKoloda koloda = new TKoloda();

            referee.create_chain(_players);

            bool bots_only = !_players.Exists(player => player is not Bot);
            const int starting_bone_count = 7;

            Console.WriteLine("\n=== РАЗДАЧА КОСТЕЙ ===");

            foreach (Player player in _players)
            {
                player.TakeBones(koloda, starting_bone_count);

                Console.WriteLine(
                    $"{player.Name} получает {starting_bone_count} костей"
                );

                if (bots_only || player is not Bot)
                {
                    player.ShowBones();
                }
            }

            referee.choose_first_player();

            Console.WriteLine("\nРасположение игроков:");
            referee.show_seating();

            Console.WriteLine(
                $"\nПосле раздачи в колоде осталось: {koloda.BoneCount}"
            );

            // Переход игры в активное состояние
            Status = GameStatus.InProgress;

            int turn_number = 1;
            string finish_reason = "Проверочный круг завершён";

            // Игровой цикл
            while (Status == GameStatus.InProgress)
            {
                PlayerHandler current_handler = referee.CurrentHandler;
                Player current_player = current_handler.Player;

                Console.WriteLine(
                    $"\n--- ХОД {turn_number} / {current_player.Name} ---"
                );

                // Выполнение хода
                current_handler.Handle(this, koloda);

                // Если игрок успешно сходил
                if (current_player.Status == PlayerStatus.Waiting)
                {
                    ShowTable();
                }

                // Рефери определяет состояние игры
                Status = referee.GetGameStatus(_players, koloda);

                // Проверяем завершение игры
                if (Status == GameStatus.Finished)
                {
                    if (current_player.Status == PlayerStatus.Waiting)
                    {
                        Winner = current_player;

                        finish_reason =
                            $"{current_player.Name} выложил все кости";
                    }
                    else
                    {
                        finish_reason =
                            "Рыба – колода пуста, все игроки пропустили ход";

                        int winner_index = referee.WhoWinsByPoints(_players);

                        Winner = winner_index == -1
                            ? null
                            : _players[winner_index];
                    }

                    break;
                }

                turn_number++;

                // Завершение проверочного круга
                if (single_round && turn_number > _players.Count)
                {
                    break;
                }

                // Передача хода следующему игроку
                referee.next_turn();

                Console.WriteLine(
                    $"Ход переходит к игроку {referee.CurrentHandler.Player.Name}"
                );
            }

            bool only_one_round_played =
                single_round && turn_number > _players.Count;

            Status = GameStatus.Finished;

            Console.WriteLine(only_one_round_played
                ? "\n=== ИТОГ ПРОВЕРКИ ==="
                : "\n=== ИТОГ ПАРТИИ ===");

            Console.WriteLine(finish_reason);

            if (Winner is Player winner)
            {
                Console.WriteLine($"Победитель: {winner.Name}");
            }
            else if (!only_one_round_played)
            {
                Console.WriteLine("Ничья");
            }

            Console.WriteLine("\nОставшиеся кости и очки:");

            foreach (Player player in _players)
            {
                Console.WriteLine(
                    $"{player.Name} – костей {player.BoneCount}, " +
                    $"очков {player.GetRemainingPoints()}"
                );
            }

            Console.WriteLine("\nИтоговые кости игроков:");

            foreach (Player player in _players)
            {
                player.ShowBones();
            }

            koloda.ShowRemainingBones();
        }

        public bool TryPlayBone(Player player, int bone_index, bool to_left)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            if (!_players.Contains(player))
            {
                return false;
            }

            if (bone_index < 0 || bone_index >= player.BoneCount)
            {
                return false;
            }

            TBone bone = player.GetBone(bone_index);
            bool result;

            if (_chain == null)
            {
                _chain = new TChain(bone);
                result = true;
            }
            else if (to_left)
            {
                result = _chain.AddLeft(bone);
            }
            else
            {
                result = _chain.AddRight(bone);
            }

            if (result)
            {
                player.RemoveBone(bone_index);
                BonePlayed?.Invoke(player, bone);
            }

            return result;
        }

        public void ShowTable()
        {
            Console.WriteLine("Игровой стол:");

            if (_chain == null)
            {
                Console.WriteLine("Стол пуст");
                return;
            }

            foreach (TBone bone in _chain.GetPlayedBones())
            {
                Console.Write($"[{bone.Left}:{bone.Right}]");
            }

            Console.WriteLine();
            Console.WriteLine(
                $"Края: слева {_chain.GetLeftEnd()}, справа {_chain.GetRightEnd()} " +
                $"| На столе: {_chain.GetPlayedBoneCount()}"
            );
        }
    }
}