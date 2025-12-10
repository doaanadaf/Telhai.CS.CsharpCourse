using System;

namespace Telhai.CS.CsharpCourse._05_WpfLinq.Models
{
    public class Song
    {
        // 1. GUID כמחרוזת
        public string Id { get; set; }

        // 2. Artist
        public string Artist { get; set; }

        // 3. Title (במקום Name)
        public string Title { get; set; }

        // 4. Duration – double בדקות
        public double Duration { get; set; }

        // 5. ToString קריא
        public override string ToString()
        {
            return $"{Title} - {Artist} ({Duration:F1} min)";
        }
    }
}
