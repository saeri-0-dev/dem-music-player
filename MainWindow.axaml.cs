using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Concept 
{
    class Track
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public int Duration { get; set; }

        public Track(string title, string artist, int duration)
        {
            Title = title;
            Artist = artist;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"{Artist} — {Title} [{Duration} sec.]";
        }
    }

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var track1 = new Track("Bohemian Rhapsody", "Queen", 354);
            var track2 = new Track("Hotel California", "Eagles", 390);
            var track3 = new Track("Shape of My Heart", "Sting", 278);

            TrackListBox.Items.Add(track1);
            TrackListBox.Items.Add(track2);
            TrackListBox.Items.Add(track3);
        }

        private void PlayBtn_Click(object? sender, RoutedEventArgs e)
        {
            if (TrackListBox.SelectedItem != null)
            {
                var selectedTrack = (Track)TrackListBox.SelectedItem;
                HowPlayingText.Text = $"{selectedTrack.Artist} — {selectedTrack.Title}";
            }
            else
            {
                HowPlayingText.Text = "Enter track!!";
            }
        }
    }
}