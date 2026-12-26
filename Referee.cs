
using System;
using System.Collections.Generic;

namespace domino
{
    internal class Referee
    {

        private readonly List<PlayerHandler> _handlers = new List<PlayerHandler>();
        private PlayerHandler? _current_handler;

        // Создать кольцевую цепочку игроков
        public void create_chain(List<Player> players)
        {
            if (players == null || players.Count < 2 || players.Count > 4)
            {
                throw new ArgumentException("Количество игроков должно быть от 2 до 4");
            }

            HashSet<Player> unique_players = new HashSet<Player>();

            foreach (Player player in players)
            {
                if (player == null || !unique_players.Add(player))
                {
                    throw new ArgumentException("Игроки не должны повторяться");
                }
            }

            _handlers.Clear();

            foreach (Player player in players)
            {
                _handlers.Add(new PlayerHandler(player));
            }

            int count = _handlers.Count;

            for (int i = 0; i < count; i++)
            {
                _handlers[i].Successor = _handlers[(i + 1) % count];
                _handlers[i].Previous = _handlers[(i - 1 + count) % count];
            }

            _current_handler = _handlers[0];
        }

        // Текущий игрок
        public PlayerHandler CurrentHandler
        {
            get
            {
                return _current_handler
                    ?? throw new InvalidOperationException("Цепочка игроков не создана");
            }
        }

        // Передача хода следующему игроку
        public void next_turn()
        {
            _current_handler = CurrentHandler.Successor
                ?? throw new InvalidOperationException(
                    "Следующий игрок не определён"
                );

            _current_handler.Player.Status = PlayerStatus.Playing;
        }

        // Отображение расположения игроков
        public void show_seating()
        {
            foreach (PlayerHandler handler in _handlers)
            {
                Console.WriteLine(
                    $"{handler.Player.Name}: " +
                    $"слева – {handler.Previous!.Player.Name}, " +
                    $"справа – {handler.Successor!.Player.Name}"
                );
            }
        }

        // Метод для определения кто ходит первым
        internal int WhoFirst(List<Player> players)
        {
            if (players == null || players.Count < 2 || players.Count > 4)
            {
                throw new ArgumentException("Количество игроков должно быть от 2 до 4");
            }

            int first_index = -1;
            int min_priority = int.MaxValue;

            // Ищем младший дубль среди всех игроков
            for (int i = 0; i < players.Count; i++)
            {
                int? min_double = players[i].GetMinDouble();

                if (min_double == null)
                {
                    continue;
                }

                int priority = min_double.Value == 0 ? 7 : min_double.Value;

                if (priority < min_priority)
                {
                    min_priority = priority;
                    first_index = i;
                }
            }

            if (first_index != -1)
            {
                return first_index;
            }

            // Если дублей нет, ищем минимальную сумму кости
            int min_sum = int.MaxValue;

            for (int i = 0; i < players.Count; i++)
            {
                int sum = players[i].GetMinSum();

                if (sum < min_sum)
                {
                    min_sum = sum;
                    first_index = i;
                }
            }

            return first_index;
        }

        public void choose_first_player()
        {
            List<Player> players = new List<Player>();

            foreach (PlayerHandler handler in _handlers)
            {
                players.Add(handler.Player);
            }

            int first_index = WhoFirst(players);

            if (first_index == -1)
            {
                throw new InvalidOperationException(
                    "Не удалось определить первого игрока"
                );
            }

            // Все игроки ожидают хода
            foreach (Player player in players)
            {
                player.Status = PlayerStatus.Waiting;
            }

            // Первый игрок начинает ход
            _current_handler = _handlers[first_index];

            _current_handler.Player.Status = PlayerStatus.Playing;

            Console.WriteLine(
                $"Первым ходит {_current_handler.Player.Name}"
            );
        }

        // Метод для определения победителя по очкам
        internal int WhoWinsByPoints(List<Player> players)
        {
            if (players == null || players.Count < 2 || players.Count > 4)
            {
                throw new ArgumentException("Количество игроков должно быть от 2 до 4");
            }

            int winner_index = -1;
            int min_points = int.MaxValue;
            bool is_tie = false; // Флаг для проверки на ничью

            for (int i = 0; i < players.Count; i++)
            {
                int points = players[i].GetRemainingPoints();

                if (points < min_points)
                {
                    min_points = points;
                    winner_index = i;
                    is_tie = false;
                }
                else if (points == min_points)
                {
                    is_tie = true;
                }
            }

            return is_tie ? -1 : winner_index;
        }

        // Определение текущего состояния игры
        public GameStatus GetGameStatus(List<Player> players, TKoloda koloda)
        {
            // Проверяем выложил ли кто-нибудь все кости
            foreach (Player player in players)
            {
                if (player.Status == PlayerStatus.Waiting &&
                    player.BoneCount == 0)
                {
                    return GameStatus.Finished;
                }
            }

            // Проверяем пропустили ли все игроки ход
            bool all_skipped = true;

            foreach (Player player in players)
            {
                if (player.Status != PlayerStatus.Skipped)
                {
                    all_skipped = false;
                    break;
                }
            }

            // Проверяем возникновение рыбы
            if (all_skipped && koloda.BoneCount == 0)
            {
                return GameStatus.Finished;
            }

            return GameStatus.InProgress;
        }
    }
}
