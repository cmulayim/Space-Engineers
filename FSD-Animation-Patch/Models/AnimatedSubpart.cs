using VRage.Game.Entity;
using VRageMath;

namespace FSD_Animation_Patch
{
    internal class AnimatedSubpart
    {
        public MyEntitySubpart Subpart;

        public Matrix OriginalMatrix;

        public float Angle;

        public float Speed = 0.015f;

        public AnimatedSubpart(MyEntitySubpart subpart)
        {
            Subpart = subpart;
            OriginalMatrix = subpart.PositionComp.LocalMatrixRef;
            Angle = 0f;
        }
    }
}
