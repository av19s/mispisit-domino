using System;
using System.Collections.Generic;

namespace domino
{
    public class Bot : Player
    {
        public int Difficulty { get; }

        public Bot(Controller controller, string name, int difficulty = 0)
            : base(controller, name)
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

            MoveCase selected_move = Difficulty switch
            {
                1 => ChooseStrategicMove(moves, left_end.Value, right_end.Value),
                2 => ChooseBlockingMove(game, moves, left_end.Value, right_end.Value),
                _ => moves[0]
            };

            string side = selected_move.ToLeft ? "слева" : "справа";

            Console.WriteLine(
                $"{Name} выбирает [{selected_move.Bone.Left}:{selected_move.Bone.Right}] " +
                $"{side} (уровень {Difficulty})"
            );

            for (int i = 0; i < BoneCount; i++)
            {
                if (ReferenceEquals(GetBone(i), selected_move.Bone))
                {
                    return game.TryPlayBone(this, i, selected_move.ToLeft);
                }
            }

            return false;
        }

        private List<MoveCase> GetMoveCases(int left_end, int right_end)
        {
            var moves = new List<MoveCase>();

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

        private MoveCase ChooseStrategicMove(
            List<MoveCase> moves, int left_end, int right_end)
        {
            MoveCase best_move = moves[0];
            int best_playable_count = -1;
            int best_points = -1;

            foreach (MoveCase move in moves)
            {
                TBone played_bone = move.Bone;
                var ends = GetEndsAfterMove(move, left_end, right_end);
                int playable_count = 0;

                for (int i = 0; i < BoneCount; i++)
                {
                    TBone bone = GetBone(i);

                    if (ReferenceEquals(bone, played_bone))
                    {
                        continue;
                    }

                    if (bone.Left == ends.Left || bone.Right == ends.Left ||
                        bone.Left == ends.Right || bone.Right == ends.Right)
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

        private MoveCase ChooseBlockingMove(
            Game game, List<MoveCase> moves, int left_end, int right_end)
        {
            int? opponent_count = game.GetOpponentBoneCount(this);

            if (!opponent_count.HasValue || opponent_count.Value == 0)
            {
                return ChooseStrategicMove(moves, left_end, right_end);
            }

            var unknown_bones = GetUnknownBones(game);
            int hand_size = opponent_count.Value;

            if (hand_size > unknown_bones.Count)
            {
                return ChooseStrategicMove(moves, left_end, right_end);
            }

            int certain_response = unknown_bones.Count - hand_size + 1;
            int best_score = int.MaxValue;
            var best_moves = new List<MoveCase>();

            foreach (MoveCase move in moves)
            {
                var ends = GetEndsAfterMove(move, left_end, right_end);
                int matches = 0;

                foreach (var bone in unknown_bones)
                {
                    if (bone.Left == ends.Left || bone.Right == ends.Left ||
                        bone.Left == ends.Right || bone.Right == ends.Right)
                    {
                        matches++;
                    }
                }

                // Если ответ гарантирован, то такие ходы имеют одинаковую оценку
                int score = Math.Min(matches, certain_response);

                if (score < best_score)
                {
                    best_score = score;
                    best_moves.Clear();
                }

                if (score == best_score)
                {
                    best_moves.Add(move);
                }
            }

            return ChooseStrategicMove(best_moves, left_end, right_end);
        }

        private List<(int Left, int Right)> GetUnknownBones(Game game)
        {
            var known_bones = new HashSet<(int Left, int Right)>();

            for (int i = 0; i < BoneCount; i++)
            {
                TBone bone = GetBone(i);
                known_bones.Add((
                    Math.Min(bone.Left, bone.Right),
                    Math.Max(bone.Left, bone.Right)
                ));
            }

            foreach (TBone bone in game.GetPlayedBones())
            {
                known_bones.Add((
                    Math.Min(bone.Left, bone.Right),
                    Math.Max(bone.Left, bone.Right)
                ));
            }

            var unknown_bones = new List<(int Left, int Right)>();

            for (int left = 0; left <= 6; left++)
            {
                for (int right = left; right <= 6; right++)
                {
                    if (!known_bones.Contains((left, right)))
                    {
                        unknown_bones.Add((left, right));
                    }
                }
            }

            return unknown_bones;
        }

        private static (int Left, int Right) GetEndsAfterMove(
            MoveCase move, int left_end, int right_end)
        {
            TBone bone = move.Bone;
            int connected_end = move.ToLeft ? left_end : right_end;
            int exposed_end = bone.Left == connected_end ? bone.Right : bone.Left;

            return move.ToLeft
                ? (exposed_end, right_end)
                : (left_end, exposed_end);
        }
    }
}