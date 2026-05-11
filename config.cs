using System.Collections.Generic;

namespace lab6
{
    public static class Config
    {
        public static int BoardX { get; set; } = 3;
        public static int BoardY { get; set; } = 4;
        public static int HyraxCount { get; set; } = 1;
        public static int RaccoonCount { get; set; } = 2;
        public static int CrocCount { get; set; } = 0;
        public static int TimeSeconds { get; set; } = 37;

        public static List<string> Scoreboard { get; set; } = new List<string>();
    }
}