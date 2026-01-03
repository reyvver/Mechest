using System;

namespace DefaultNamespace.Utils
{
    public static class Miscellaneous
    {
        public static bool ApproximatelyEqual(this float a, float b) => Math.Abs(a - b) < 0.05f;
        public static bool ApproximatelyEqualOrMore(this float a, float b) => Math.Abs(a - b) < 0.05f || a > b;
    }
}