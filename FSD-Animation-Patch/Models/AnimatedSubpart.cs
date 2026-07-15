using VRage.Game.Entity;
using VRageMath;

namespace FSD_Animation_Patch
{
    internal class AnimatedSubpart
    {
        /// <summary>
        /// Actual subpart entity.
        /// </summary>
        public MyEntitySubpart Subpart;

        /// <summary>
        /// Original transform loaded from the model.
        /// We always rotate relative to this matrix.
        /// </summary>
        public Matrix OriginalMatrix;

        /// <summary>
        /// Current rotation angle (radians).
        /// </summary>
        public float Angle;

        /// <summary>
        /// Rotation speed (radians/frame for now).
        /// We'll make this configurable later.
        /// </summary>
        public float Speed = 0.015f;
    }
}
