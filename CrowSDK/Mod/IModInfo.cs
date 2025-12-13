namespace CrowSDK.Mod
{
    /// <summary>
    /// Metadata describing a mod.
    /// </summary>
    public interface IModInfo
    {
        string Id { get; }
        string Name { get; }
        string Version { get; }

        /// <summary>Author name, or null if not specified.</summary>
        string Author { get; }

        /// <summary>Description, or null if not specified.</summary>
        string Description { get; }

        /// <summary>Website URL, or null if not specified.</summary>
        string Website { get; }
    }
}