using System;
using CrowSDK.Logging;

namespace CrowSDK.Mod
{

    /// <summary>
    /// Minimal surface exposed by the host to mods.
    /// </summary>
    public interface IModContext
    {
        /// <summary>Logger scoped to this mod.</summary>
        ILogService Log { get; }

        /// <summary>Metadata of the current mod.</summary>
        IModInfo Info { get; }

        /// <summary>
        /// Service provider for host services.
        /// </summary>
        IServiceProvider Services { get; }
    }
}