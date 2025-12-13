using System;

namespace CrowSDK.Logging
{

    /// <summary>
    /// Logging contract exposed to mods.
    /// The host decides how logs are handled.
    /// </summary>
    public interface ILogService
    {
        void Info(string message);
        void Warn(string message);
        void Error(string message, Exception ex = null);
    }
}