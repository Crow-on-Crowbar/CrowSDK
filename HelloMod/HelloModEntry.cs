using CrowSDK.Mod;

namespace HelloMod
{

    [CrowMod("com.crow.hellomod")]
    public sealed class HelloModEntry : ICrowMod
    {
        public void OnLoad(IModContext context)
            => context.Log.Info("Hello from CrowSDK!");

        public void OnUnload()
        {
        }
    }
}