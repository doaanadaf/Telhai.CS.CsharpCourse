using System;
using System.Collections.Generic;
using Telhai.CS.CsharpCourse._05_WpfLinq.Models;

namespace Telhai.CS.CsharpCourse._05_WpfLinq.Services
{
    public class RandomSongService : ISongService
    {
        // ---------- Singleton ----------
        private static readonly RandomSongService _instance = new RandomSongService();
        public static RandomSongService Instance => _instance;

        private readonly Random _rnd = new Random();

        // "בנק" אמנים
        private readonly string[] _artists =
        {
            "Arik Einstein", "Shlomo Artzi", "Eyal Golan",
            "Omer Adam", "Noa Kirel", "Static & Ben El",
            "Sarit Hadad", "Ishay Ribo"
        };

        // "בנק" שמות שירים
        private readonly string[] _titles =
        {
            "Summer Night", "Blue Sky", "Forever",
            "Tel-Hai Groove", "My Love", "Rainbow Road",
            "End of Day", "Crazy Beat", "Dreaming", "Sunrise"
        };

        // ctor פרטי – כדי שלא ייצרו מופעים נוספים
        private RandomSongService() { }

        public List<Song> GenerateSongs(int count)
        {
            var list = new List<Song>();

            for (int i = 0; i < count; i++)
            {
                var song = new Song
                {
                    Id = Guid.NewGuid().ToString(), // GUID כמחרוזת
                    Artist = _artists[_rnd.Next(_artists.Length)],
                    Title = _titles[_rnd.Next(_titles.Length)],

                    // אורך אקראי בין 2.0 ל־10.0
                    Duration = Math.Round(2.0 + _rnd.NextDouble() * 8.0, 1)
                };

                list.Add(song);
            }

            return list;
        }
    }
}
