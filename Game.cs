using System;
using System.Collections.Generic;

namespace domino
{
    public class Game
    {
        // Идентификатор игры
        public int Game_id { get; private set; }

        // Игроки и игровая цепочка
        private readonly List<Player> _players = new List<Player>();
        private TChain? _chain; // Игровая цепочка

        private bool _started;

        public Player? Winner { get; private set; } // Сохраняем победителя

        // Добавление игрока в игру
        public void add_player(Player player)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            if (_started)
            {
                throw new InvalidOperationException("Партия уже началась");
            }

            if (_players.Count >= 4)
            {
                throw new InvalidOperationException("В партии может быть не больше четырёх игроков");
            }

            if (_players.Contains(player))
            {
                throw new ArgumentException("Этот игрок уже добавлен", nameof(player));
            }

            _players.Add(player);

            string player_type = player is Bot ? "бот" : "человек";
            Console.WriteLine($"Добавлен игрок {player.Name} ({player_type})");
        }

        // Событие успешного хода
        public event Action<Player, TBone>? BonePlayed;

        public Game(int game_id)
        {
            Game_id = game_id;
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

        // Получение сыгранных костей для второго уровня стратегии
        internal TBone[] GetPlayedBones()
        {
            return _chain?.GetPlayedBones() ?? Array.Empty<TBone>();
        }

        // Получение количества костей у противника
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

            if (_started)
            {
                throw new InvalidOperationException("Игра уже запущена");
            }

            if (_players.Count < 2)
            {
                throw new InvalidOperationException("Для начала партии нужны хотя бы два игрока");
            }

            _started = true;
            TKoloda koloda = new TKoloda();

            referee.create_chain(_players);

            bool bots_only = !_players.Exists(player => player is not Bot);

            // Раздача костей игрокам
            const int starting_bone_count = 7;

            Console.WriteLine("\nРаздача костей:");

            foreach (Player player in _players)
            {
                player.TakeBones(koloda, starting_bone_count);
                Console.WriteLine($"{player.Name} получает {starting_bone_count} костей");

                if (bots_only || player is not Bot)
                {
                    player.ShowBones();
                }
            }

            referee.choose_first_player();

            Console.WriteLine("\nРасположение игроков:");
            referee.show_seating();

            Console.WriteLine($"\nПосле раздачи в колоде осталось: {koloda.BoneCount}");

            int consecutive_passes = 0;
            int turn_number = 1;

            while (!single_round || turn_number <= _players.Count)
            {
                // Получаем текущего обработчика
                PlayerHandler current_handler = referee.CurrentHandler;
                Player current_player = current_handler.Player;

                Console.WriteLine($"\nХод {turn_number}: {current_player.Name}");

                // Выполняем ход
                current_handler.Handle(this, koloda);

                if (current_handler.LastTurnSucceeded)
                {
                    // Успешный ход сбрасывает счётчик пропусков
                    consecutive_passes = 0;

                    ShowTable();

                    // Проверяем победу
                    if (current_player.BoneCount == 0)
                    {
                        Console.WriteLine($"\n{current_player.Name} выложил все кости и победил");
                        Console.WriteLine($"\nПобедитель: {current_player.Name}");
                        break;
                    }
                }
                else
                {
                    consecutive_passes++;

                    // Проверяем возникновение рыбы
                    if (consecutive_passes >= _players.Count &&
                        koloda.BoneCount == 0)
                    {
                        Console.WriteLine("\nКолода пуста, все игроки подряд пропустили ход");

                        show_fish_result(referee);
                        break;
                    }
                }

                // Передаём ход следующему игроку
                referee.next_turn();
                turn_number++;

                if (!single_round || turn_number <= _players.Count)
                {
                    Console.WriteLine($"Ход переходит к игроку {referee.CurrentHandler.Player.Name}");
                }
            }

            if (single_round && turn_number > _players.Count)
            {
                Console.WriteLine("\nПроверочный круг завершён");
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

        // Определение результата при рыбе
        private void show_fish_result(Referee referee)
        {
            int winner_index = referee.WhoWinsByPoints(_players);

            if (winner_index == -1)
            {
                Console.WriteLine("Ничья!");
            }
            else
            {
                Winner = _players[winner_index];
                Console.WriteLine($"Победитель: {_players[winner_index].Name}");
            }
        }

        // Постановка кости на стол
        public bool TryPlayBone(
            Player player,
            int bone_index,
            bool to_left
            )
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

            // Если стол пустой - создаём цепочку
            if (_chain == null)
            {
                _chain = new TChain(bone);
                result = true;
            }
            else if (to_left)
            {
                // Добавляем кость слева
                result = _chain.AddLeft(bone);
            }
            else
            {
                // Добавляем кость справа
                result = _chain.AddRight(bone);
            }

            // Действия после успешного хода
            if (result)
            {
                player.RemoveBone(bone_index);
                BonePlayed?.Invoke(player, bone);
            }

            return result;
        }

        // Отображение игрового стола
        public void ShowTable()
        {
            Console.WriteLine("Игровой стол:");

            if (IsTableEmpty)
            {
                Console.WriteLine("Стол пуст");
                return;
            }

            foreach (TBone bone in _chain!.GetPlayedBones())
            {
                Console.Write($"[{bone.Left}:{bone.Right}]");
            }

            Console.WriteLine();

            Console.WriteLine($"Левый конец: {_chain.GetLeftEnd()}");
            Console.WriteLine($"Правый конец: {_chain.GetRightEnd()}");

            Console.WriteLine(
                $"Сыграно костей: {_chain.GetPlayedBoneCount()}"
            );
        }
    }
}
