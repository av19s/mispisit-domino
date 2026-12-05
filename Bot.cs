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

            // Первая стратегия - выбрать первый допустимый вариант
            MoveCase selected_move = moves[0];

            for (int i = 0; i < BoneCount; i++)
            {
                if (object.ReferenceEquals(GetBone(i), selected_move.Bone))
                {
                    return game.TryPlayBone(this, i, selected_move.ToLeft);
                }
            }

            return false;
        }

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
    }
}