using System;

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
        public bool LastTurnSucceeded { get; private set; }

        public PlayerHandler(Player player)
        {
            Player = player ?? throw new ArgumentNullException(nameof(player));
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

            // Пытаемся сделать ход
            LastTurnSucceeded = TryMakeMove(game);

            // Если ход невозможен, берём одну кость
            if (!LastTurnSucceeded && koloda.BoneCount > 0)
            {
                Player.TakeBone(koloda);

                Console.WriteLine($"{Player.Name} взял одну кость");

                LastTurnSucceeded = TryMakeMove(game);
            }

            // Если ход по-прежнему невозможен
            if (!LastTurnSucceeded)
            {
                SkipTurn();
            }
        }

        // Выполнение стартового хода
        private bool TryMakeFirstMove(Game game)
        {
            int? min_double = Player.GetMinDouble();
            int min_sum = Player.GetMinSum();

            for (int i = 0; i < Player.BoneCount; i++)
            {
                TBone bone = Player.GetBone(i);

                if (min_double != null)
                {
                    // Ищем младший дубль
                    if (bone.Left == min_double.Value &&
                        bone.Right == min_double.Value)
                    {
                        return game.TryPlayBone(Player, i, false);
                    }
                }
                else
                {
                    // Ищем кость с минимальной суммой
                    if (bone.Left + bone.Right == min_sum)
                    {
                        return game.TryPlayBone(Player, i, false);
                    }
                }
            }

            return false;
        }

        // Попытка сделать ход
        private bool TryMakeMove(Game game)
        {
            // Если стол пустой, выполняем стартовый ход
            if (game.IsTableEmpty)
            {
                return TryMakeFirstMove(game);
            }

            // Перебираем кости игрока
            for (int i = 0; i < Player.BoneCount; i++)
            {
                // Пробуем поставить справа
                if (game.TryPlayBone(Player, i, false))
                {
                    return true;
                }

                // Пробуем поставить слева
                if (game.TryPlayBone(Player, i, true))
                {
                    return true;
                }
            }

            return false;
        }

        // Пропуск хода
        private void SkipTurn()
        {
            Console.WriteLine($"{Player.Name} пропускает ход");
        }
    }
}
