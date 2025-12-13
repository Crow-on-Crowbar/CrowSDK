using System;

namespace CrowSDK.Mod
{
    /// <summary>
    /// Declares the minimum CrowSDK API level required by the mod.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class RequiresApiAttribute : Attribute
    {
        public int MinApiLevel { get; }

        public RequiresApiAttribute(int minApiLevel)
        {
            if (minApiLevel < 1)
                throw new ArgumentOutOfRangeException(nameof(minApiLevel));

            MinApiLevel = minApiLevel;
        }
    }
}