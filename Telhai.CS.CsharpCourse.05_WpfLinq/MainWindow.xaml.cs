using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Telhai.CS.CsharpCourse._05_WpfLinq.Models;
using Telhai.CS.CsharpCourse._05_WpfLinq.Services;

namespace Telhai.CS.CsharpCourse._05_WpfLinq
{
    public partial class MainWindow : Window
    {
        private readonly ISongService _songService = RandomSongService.Instance;

        // הרשימה המקורית – כל השירים (Load + Add)
        private List<Song> _allSongs = new List<Song>();

        // למיונים Toggle
        private bool _durationAscending = true;
        private bool _titleAscending = true;

        public MainWindow()
        {
            InitializeComponent();
            BindAndUpdate(_allSongs); // ריק בהתחלה – מאפס תוויות
        }

        // ---------- עוזר: קישור לרשימה + עדכון סטטיסטיקות ----------
        private void BindAndUpdate(IEnumerable<Song> songs)
        {
            var list = songs.ToList();
            songsListBox.ItemsSource = list;
            UpdateStatistics(list);
        }

        private void UpdateStatistics(IList<Song> songs)
        {
            if (songs == null || songs.Count == 0)
            {
                lblTotalDuration.Content = "0";
                lblAverageLength.Content = "0";
                lblLongestSong.Content = "-";
                return;
            }

            double total = songs.Sum(s => s.Duration);
            double avg = songs.Average(s => s.Duration);
            double max = songs.Max(s => s.Duration);
            Song longest = songs.First(s => s.Duration == max);

            lblTotalDuration.Content = $"{total:F1} min";
            lblAverageLength.Content = $"{avg:F2} min";
            lblLongestSong.Content = $"{longest.Title} - {longest.Artist} ({longest.Duration:F1} min)";
        }

        // ---------- Load 50 Songs ----------
        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            _allSongs = _songService.GenerateSongs(50);
            BindAndUpdate(_allSongs);
        }

        // ---------- Delete Selected ----------
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (songsListBox.SelectedItem is not Song selected)
            {
                MessageBox.Show("Please select a song to delete.",
                    "Delete", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _allSongs.Remove(selected);
            BindAndUpdate(_allSongs);
        }

        // ---------- Add Song ----------
        private void btnAddSong_Click(object sender, RoutedEventArgs e)
        {
            string id = txtId.Text.Trim();
            string title = txtTitle.Text.Trim();
            string artist = txtArtist.Text.Trim();
            string durText = txtDuration.Text.Trim();

            // 1. לא ריק
            if (string.IsNullOrWhiteSpace(id) ||
                string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(artist) ||
                string.IsNullOrWhiteSpace(durText))
            {
                MessageBox.Show("All fields are required.",
                    "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Duration 1–10
            if (!double.TryParse(durText, out double duration) ||
                duration < 1.0 || duration > 10.0)
            {
                MessageBox.Show("Duration must be a number between 1 and 10.",
                    "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // (אופציונלי) Id ייחודי
            if (_allSongs.Any(s => s.Id == id))
            {
                MessageBox.Show("Song with this Id already exists.",
                    "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var song = new Song
            {
                Id = id,
                Title = title,
                Artist = artist,
                Duration = duration
            };

            _allSongs.Add(song);
            BindAndUpdate(_allSongs);

            txtId.Clear();
            txtTitle.Clear();
            txtArtist.Clear();
            txtDuration.Clear();
        }

        // ---------- Sort by Duration (Toggle ↑/↓) ----------
        private void btnSortDuration_Click(object sender, RoutedEventArgs e)
        {
            if (!_allSongs.Any()) return;

            IEnumerable<Song> ordered = _durationAscending
                ? _allSongs.OrderBy(s => s.Duration)
                : _allSongs.OrderByDescending(s => s.Duration);

            _durationAscending = !_durationAscending;
            BindAndUpdate(ordered);
        }

        // ---------- Sort by Title (Toggle ↑/↓) ----------
        private void btnSortTitle_Click(object sender, RoutedEventArgs e)
        {
            if (!_allSongs.Any()) return;

            IEnumerable<Song> ordered = _titleAscending
                ? _allSongs.OrderBy(s => s.Title)
                : _allSongs.OrderByDescending(s => s.Title);

            _titleAscending = !_titleAscending;
            BindAndUpdate(ordered);
        }

        // ---------- Search ----------
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (!_allSongs.Any()) return;

            string term = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(term))
            {
                // תיבה ריקה → הרשימה המקורית ממיונת לפי Title בסדר עולה
                var ordered = _allSongs.OrderBy(s => s.Title);
                BindAndUpdate(ordered);
                return;
            }

            var results = _allSongs
                .Where(s =>
                    s.Title.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    s.Artist.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(s => s.Title); // אפשרי לפי דרישה

            BindAndUpdate(results);
        }

        // ---------- Short Hits (< 3 דקות) ----------
        private void btnShortHits_Click(object sender, RoutedEventArgs e)
        {
            if (!_allSongs.Any()) return;

            var shortHits = _allSongs
                .Where(s => s.Duration < 3.0)
                .OrderBy(s => s.Title);   // לפי כותרת בסדר עולה

            BindAndUpdate(shortHits);
        }

        // ---------- Group By Artist ----------
        private void btnGroupBy_Click(object sender, RoutedEventArgs e)
        {
            if (!_allSongs.Any()) return;

            var groups = _allSongs
                .GroupBy(s => s.Artist)
                .OrderBy(g => g.Key);

            var sb = new StringBuilder();

            foreach (var g in groups)
            {
                sb.AppendLine($"{g.Key}: {g.Count()} songs");
            }

            MessageBox.Show(sb.ToString(),
                "Songs by Artist",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
