using System;
using System.Collections.Generic;
using System.Reflection;
using Sandbox.Game.Entities;
using SpaceEngineers.Game.EntityComponents.Blocks;
using VRage.Game.Entity;
using VRageMath;

namespace FSD_Animation_Patch
{
    internal class AnimationController
    {
        private readonly MyCubeBlock block;

        private readonly List<MyRotatingSubpartComponent> rotators =
            new List<MyRotatingSubpartComponent>();

        private readonly Dictionary<MyRotatingSubpartComponent, MethodInfo> startMethods =
            new Dictionary<MyRotatingSubpartComponent, MethodInfo>();

        private readonly Dictionary<MyRotatingSubpartComponent, MethodInfo> stopMethods =
            new Dictionary<MyRotatingSubpartComponent, MethodInfo>();

        private readonly Dictionary<MyRotatingSubpartComponent, MethodInfo> speedMethods =
            new Dictionary<MyRotatingSubpartComponent, MethodInfo>();

        private readonly List<AnimatedSubpart> animatedSubparts = new List<AnimatedSubpart>();

        private bool initialized;
        private bool running;

        private const float BaseSpeed = 1.0f;
        private const float BoostSpeed = 5.0f;

        public AnimationController(MyCubeBlock block)
        {
            this.block = block;

            Logger.Log("Controller initialized : "
                + block.BlockDefinition.Id.SubtypeName);
        }

        public void Update()
        {
            if (!initialized)
            {
                Initialize();
                initialized = true;
            }

            if (block.IsWorking)
            {
                if (!running)
                {
                    Logger.Log("Starting animation");

                    foreach (var part in animatedSubparts)
                    {
                        part.Angle += part.Speed;

                        Matrix rotation = Matrix.CreateRotationY(part.Angle);
                        Matrix localMatrix = rotation * part.OriginalMatrix;

                        part.Subpart.PositionComp.SetLocalMatrix(ref localMatrix);
                    }

                    foreach (var rotator in rotators)
                    {
                        Logger.Log("Invoking Start : " + rotator.SubtypeId);

                        startMethods[rotator]?.Invoke(rotator, null);

                        Logger.Log("Start invoked");

                        speedMethods[rotator]?.Invoke(
                            rotator,
                            new object[]
                            {
                        BaseSpeed,
                        BoostSpeed
                            });

                        Logger.Log("Speed invoked");
                    }

                    running = true;
                }
            }
            else
            {
                if (running)
                {
                    Logger.Log("Stopping animation");

                    foreach (var rotator in rotators)
                    {
                        Logger.Log("Invoking Stop : " + rotator.SubtypeId);

                        stopMethods[rotator]?.Invoke(rotator, null);

                        Logger.Log("Stop invoked");
                    }

                    running = false;
                }
            }
        }

        private void Initialize()
        {
            animatedSubparts.Clear();

            var cylinder1 = FindSubpart(block, "JumpDriveReskin_Cylinders1");
            var cylinder2 = FindSubpart(block, "JumpDriveReskin_Cylinders2");

            if (cylinder1 != null)
            {
                animatedSubparts.Add(new AnimatedSubpart(cylinder1));
                Logger.Log("Found subpart : JumpDriveReskin_Cylinders1");
            }
            else
            {
                Logger.Log("Subpart NOT FOUND : JumpDriveReskin_Cylinders1");
            }

            if (cylinder2 != null)
            {
                animatedSubparts.Add(new AnimatedSubpart(cylinder2));
                Logger.Log("Found subpart : JumpDriveReskin_Cylinders2");
            }
            else
            {
                Logger.Log("Subpart NOT FOUND : JumpDriveReskin_Cylinders2");
            }

            Logger.Log($"Animated subparts : {animatedSubparts.Count}");
        }

        private static MyEntitySubpart FindSubpart(MyEntity entity, string name)
        {
            if (entity?.Subparts == null)
                return null;

            foreach (var pair in entity.Subparts)
            {
                if (pair.Key.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return pair.Value;

                var child = FindSubpart(pair.Value, name);

                if (child != null)
                    return child;
            }

            return null;
        }
    }
}
