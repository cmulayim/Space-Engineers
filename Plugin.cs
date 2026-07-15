using VRage.Plugins;

namespace FSD_Animation_Patch
{
    public class Plugin : IPlugin
    {
        private readonly AnimationManager animationManager = new AnimationManager();

        public void Init(object gameInstance)
        {
            Logger.Log("Plugin initialized");
        }

        public void Update()
        {
            animationManager.Update();
        }

        public void Dispose()
        {
            Logger.Log("Plugin disposed");
        }
    }
}