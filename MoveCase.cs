namespace domino
{
    public class MoveCase
    {
        public TBone Bone { get; }
        public bool ToLeft { get; }

        public MoveCase(TBone bone, bool to_left)
        {
            Bone = bone;
            ToLeft = to_left;
        }
    }
}