namespace CrowSDK.Mod
{
    /// <summary>
    /// Mod entrypoint.
    /// </summary>
    public interface ICrowMod
    {
        /// <summary>Called when the mod is loaded.</summary>
        void OnLoad(IModContext context);

        /// <summary>Called when the mod is unloaded.</summary>
        void OnUnload();
    }
}