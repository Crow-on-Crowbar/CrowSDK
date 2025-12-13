using System;

namespace CrowSDK.Mod
{

    /// <summary>
    /// Marks a class as a mod entry type.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class CrowModAttribute : Attribute
    {
        /// <summary>Stable mod identifier.</summary>
        public string Id { get; }

        public CrowModAttribute(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Mod id cannot be null or empty.", nameof(id));

            Id = id;
        }
    }
}