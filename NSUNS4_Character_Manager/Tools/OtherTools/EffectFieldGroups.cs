using System;
using System.ComponentModel;
using System.Drawing;

namespace NSUNS4_Character_Manager
{
    /// <summary>
    /// Property-grid group names for the Particle and Trail editors. The leading tabs are invisible
    /// and only set the order: a property grid sorts its groups by name.
    /// </summary>
    internal static class EffectFieldGroups
    {
        public const string Links = "\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\tLinks";
        public const string Emission = "\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\tEmission";
        public const string SpawnPoint = "\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\tSpawn point";
        public const string DirectionAndSpeed = "\t\t\t\t\t\t\t\t\t\t\t\t\t\t\tDirection and speed";
        public const string LifetimeAndFading = "\t\t\t\t\t\t\t\t\t\t\t\t\t\tLifetime and fading";
        public const string TrailShape = "\t\t\t\t\t\t\t\t\t\t\t\t\tTrail shape";
        public const string Fading = "\t\t\t\t\t\t\t\t\t\t\t\tFading";
        public const string Size = "\t\t\t\t\t\t\t\t\t\t\tSize";
        public const string Width = "\t\t\t\t\t\t\t\t\t\tWidth";
        public const string Color = "\t\t\t\t\t\t\t\t\tColor";
        public const string Drawing = "\t\t\t\t\t\t\t\tDrawing";
        public const string Force = "\t\t\t\t\t\t\tForce";
        public const string ResponseToForces = "\t\t\t\t\t\tResponse to forces";
        public const string Shape = "\t\t\t\t\tShape";
        public const string Texture = "\t\t\t\tTexture";
        public const string Timeline = "\t\t\tTimeline";
        public const string LinkedChunk = "\t\tLinked chunk";
        public const string Unused = "\tUnused (saved unchanged)";
    }

    /// <summary>Converts the 0-1 color channels stored in effect files to a picker color and back.</summary>
    internal static class EffectColor
    {
        public static Color ToColor(float r, float g, float b)
        {
            return Color.FromArgb(ToByte(r), ToByte(g), ToByte(b));
        }

        public static float ToChannel(byte value)
        {
            return value / 255f;
        }

        private static int ToByte(float value)
        {
            if (float.IsNaN(value) || value <= 0f)
                return 0;
            if (value >= 1f)
                return 255;
            return (int)Math.Round(value * 255f, MidpointRounding.AwayFromZero);
        }
    }
}
