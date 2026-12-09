using System.Collections.Generic;

namespace domino
{
    public class Bot : Player
    {
        public int Difficulty { get; }

        public Bot(Controller controller, string name, int difficulty = 0): base(controller, name)
        {
            Difficulty = difficulty;
        }

        // Попытка сделать ход в игре. Возвращает true, если ход был успешным, иначе false
        public bool TryMakeMove(Game game)
        {
            int? left_end = game.GetLeftEnd();
            int? right_end = game.GetRightEnd();

            if (!left_end.HasValue || !right_end.HasValue)
            {
                return false;
            }

            List<MoveCase> moves = GetMoveCases(left_end.Value, right_end.Value);

            if (moves.Count == 0)
            {
                return false;
            }

            MoveCase selected_move = Difficulty == 1 ? ChooseStrategicMove(moves, left_end.Value, right_end.Value): moves[0];

            string strategy = Difficulty == 1 ? "оценка будущих ходов" : "первый допустимый вариант";

            string side = selected_move.ToLeft ? "слева" : "справа";

            Console.WriteLine(
                $"{Name} выбирает [{selected_move.Bone.Left}:{selected_move.Bone.Right}] " +
                $"{side}. Стратегия – {strategy}"
            );

            for (int i = 0; i < BoneCount; i++)
            {
                if (object.ReferenceEquals(GetBone(i), selected_move.Bone))
                {
                    return game.TryPlayBone(this, i, selected_move.ToLeft);
                }
            }

            return false;
        }

        // Получение всех возможных ходов для текущего состояния игры
        private List<MoveCase> GetMoveCases(int left_end, int right_end)
        {
            List<MoveCase> moves = new List<MoveCase>();

            for (int i = 0; i < BoneCount; i++)
            {
                TBone bone = GetBone(i);

                if (bone.Left == right_end || bone.Right == right_end)
                {
                    moves.Add(new MoveCase(bone, false));
                }

                if (bone.Left == left_end || bone.Right == left_end)
                {
                    moves.Add(new MoveCase(bone, true));
                }
            }

            return moves;
        }

        // Выбор стратегического хода
        private MoveCase ChooseStrategicMove(
            List<MoveCase> moves,
            int left_end,
            int right_end)
        {
            MoveCase best_move = moves[0];
            int best_playable_count = -1;
            int best_points = -1;

            foreach (MoveCase move in moves)
            {
                TBone played_bone = move.Bone;
                int connected_end = move.ToLeft ? left_end : right_end;
                int exposed_end = played_bone.Left == connected_end
                    ? played_bone.Right
                    : played_bone.Left;

                int next_left = move.ToLeft ? exposed_end : left_end;
                int next_right = move.ToLeft ? right_end : exposed_end;

                int playable_count = 0;

                for (int i = 0; i < BoneCount; i++)
                {
                    TBone bone = GetBone(i);

                    if (object.ReferenceEquals(bone, played_bone))
                    {
                        continue;
                    }

                    if (bone.Left == next_left || bone.Right == next_left ||
                        bone.Left == next_right || bone.Right == next_right)
                    {
                        playable_count++;
                    }
                }

                int points = played_bone.Left + played_bone.Right;

                if (playable_count > best_playable_count ||
                    (playable_count == best_playable_count && points > best_points))
                {
                    best_move = move;
                    best_playable_count = playable_count;
                    best_points = points;
                }
            }

            return best_move;
        }
    }
}