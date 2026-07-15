using System;
using System.Collections.Generic;
using System.Reflection;
using Sandbox.Game.Entities;
using SpaceEngineers.Game.EntityComponents.Blocks;
using VRage.Game.Entity;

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
            foreach (var component in block.Components)
            {
                var rotator = component as MyRotatingSubpartComponent;

                if (rotator == null)
                    continue;

                rotators.Add(rotator);

                var type = rotator.GetType();

                startMethods[rotator] =
                    type.GetMethod(
                        "Start",
                        BindingFlags.Instance | BindingFlags.NonPublic);

                stopMethods[rotator] =
                    type.GetMethod(
                        "Stop",
                        BindingFlags.Instance | BindingFlags.NonPublic);

                speedMethods[rotator] =
                    type.GetMethod(
                        "SetVariableSpeed",
                        BindingFlags.Instance | BindingFlags.Public);

                Logger.Log("Cached rotator : " + rotator.SubtypeId);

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

                Logger.Log(
                    startMethods[rotator] != null
                        ? "Start() cached"
                        : "Start() NOT FOUND");

                Logger.Log(
                    stopMethods[rotator] != null
                        ? "Stop() cached"
                        : "Stop() NOT FOUND");

                Logger.Log(
                    speedMethods[rotator] != null
                        ? "SetVariableSpeed() cached"
                        : "SetVariableSpeed() NOT FOUND");
            }

            Logger.Log($"Found {rotators.Count} rotating components.");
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
