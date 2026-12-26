using System;
using System.IO;

namespace domino
{
    public class PlayerHandler
    {
        public Player Player { get; }

        // Следующий игрок (справа)
        public PlayerHandler? Successor { get; set; }

        // Предыдущий игрок (слева)
        public PlayerHandler? Previous { get; set; }

        // Удалось ли сделать ход
        //public bool LastTurnSucceeded { get; private set; }

        public PlayerHandler(Player player)
        {
            Player = player ?? throw new ArgumentNullException(nameof(player));
        }

        private bool TryMakeHumanMove(Game game)
        {
            int? left_end = game.GetLeftEnd();
            int? right_end = game.GetRightEnd();
            bool has_playable_bone = false;

            for (int i = 0; i < Player.BoneCount; i++)
            {
                TBone bone = Player.GetBone(i);

                if (bone.Left == left_end || bone.Right == left_end ||
                    bone.Left == right_end || bone.Right == right_end)
                {
                    has_playable_bone = true;
                    break;
                }
            }

            if (!has_playable_bone)
            {
                return false;
            }

            Console.WriteLine($"Кости игрока {Player.Name}:");

            for (int i = 0; i < Player.BoneCount; i++)
            {
                TBone bone = Player.GetBone(i);
                Console.WriteLine($"{i + 1}. [{bone.Left}:{bone.Right}]");
            }

            Console.WriteLine($"Края стола: слева {left_end}, справа {right_end}");

            while (true)
            {
                Console.Write("Номер кости: ");
                string number_input = Console.ReadLine() ?? throw new EndOfStreamException();

                if (!int.TryParse(number_input, out int bone_number) ||
                    bone_number < 1 || bone_number > Player.BoneCount)
                {
                    Console.WriteLine("Введи номер кости из списка");
                    continue;
                }

                Console.Write("Сторона (л — слева, п — справа): ");
                string side_input = Console.ReadLine() ?? throw new EndOfStreamException();

                bool to_left;

                switch (side_input.Trim().ToLowerInvariant())
                {
                    case "л":
                        to_left = true;
                        break;
                    case "п":
                        to_left = false;
                        break;
                    default:
                        Console.WriteLine("Введи 'л' или 'п'");
                        continue;
                }

                if (game.TryPlayBone(Player, bone_number - 1, to_left))
                {
                    return true;
                }

                Console.WriteLine("Кость не подходит к выбранному краю. Попробуй снова");
            }
        }

        // Выполнение одного хода
        public void Handle(Game game, TKoloda koloda)
        {
            if (game == null)
            {
                throw new ArgumentNullException(nameof(game));
            }

            if (koloda == null)
            {
                throw new ArgumentNullException(nameof(koloda));
            }

            // Игрок начинает ход
            Player.Status = PlayerStatus.Playing;

            bool move_succeeded = TryMakeMove(game);

            // Если ход невозможен, берём одну кость
            if (!move_succeeded && koloda.BoneCount > 0)
            {
                Player.TakeBone(koloda);

                Console.WriteLine($"{Player.Name} взял одну кость");

                move_succeeded = TryMakeMove(game);
            }

            // Определяем состояние игрока после хода
            if (move_succeeded)
            {
                Player.Status = PlayerStatus.Waiting;
            }
            else
            {
                SkipTurn();
            }
        }

        // Выполнение стартового хода
        private bool TryMakeMove(Game game)
        {
            if (game.IsTableEmpty)
            {
                return TryMakeFirstMove(game);
            }

            if (Player is Bot bot)
            {
                return bot.TryMakeMove(game);
            }

            return TryMakeHumanMove(game);
        }

        private bool TryMakeFirstMove(Game game)
        {
            int? min_double = Player.GetMinDouble();
            int min_sum = Player.GetMinSum();

            for (int i = 0; i < Player.BoneCount; i++)
            {
                TBone bone = Player.GetBone(i);

                bool is_starting_bone = min_double.HasValue
                    ? bone.Left == min_double.Value && bone.Right == min_double.Value
                    : bone.Left + bone.Right == min_sum;

                if (is_starting_bone)
                {
                    return game.TryPlayBone(Player, i, false);
                }
            }

            return false;
        }

        // Пропуск хода
        private void SkipTurn()
        {
            Player.Status = PlayerStatus.Skipped;

            Console.WriteLine($"{Player.Name} пропускает ход");
        }
    }
}
