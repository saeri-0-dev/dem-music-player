using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.ObjectModel;

namespace Concept 
{
    public class Track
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
        public ObservableCollection<Track> Tracks {get; set;}

        public MainWindow()
        {
            InitializeComponent();

            Tracks = new ObservableCollection<Track>
            {
                new Track("Bohemian Rhapsody", "Queen", 354),
                new Track("Hotel California", "Eagles", 390),
                new Track("Shape of My Heart", "Sting", 278)  
            };

            this.DataContext = this;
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