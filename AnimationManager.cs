using System.Collections.Generic;
using Sandbox.Game.Entities;

namespace FSD_Animation_Patch
{
    internal class AnimationManager
    {
        private readonly Dictionary<long, AnimationController> controllers =
            new Dictionary<long, AnimationController>();

        public void Update()
        {
            var entities = MyEntities.GetEntities();

            if (entities.Count == 0)
                return;

            foreach (var entity in entities)
            {
                var grid = entity as MyCubeGrid;

                if (grid == null)
                    continue;

                foreach (var slim in grid.CubeBlocks)
                {
                    if (slim?.FatBlock == null)
                        continue;

                    var subtype =
                        slim.FatBlock.BlockDefinition?.Id.SubtypeName;

                    if (subtype != "FSDriveReskinLarge")
                        continue;

                    if (controllers.ContainsKey(grid.EntityId))
                        break;

                    var controller =
                        new AnimationController(slim.FatBlock);

                    controllers.Add(grid.EntityId, controller);

                    Logger.Log("Controller created : " + grid.DisplayName + "  Block = " + slim.FatBlock.BlockDefinition.Id.SubtypeName);
                }
            }

            foreach (var controller in controllers.Values)
            {
                controller.Update();
            }
        }
    }
}