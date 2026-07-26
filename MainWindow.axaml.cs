using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Microsoft.VisualBasic;
using new_test.ViewModels;


namespace new_test.Views
{
    public class Track
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public int Duration { get; set; }

        public Track ( string title, string artist, int duration)
        {
            Title = title;
            Artist = artist;
            Duration = duration;
        }

        public override string ToString()
        {
            return $"{Title} - {Artist} [{Duration}]";
        }

        public string DelTrack()
        {
            return $"{Title} - {Artist} DELETE!";
        }
    }


    public partial class MainWindow: Window, INotifyPropertyChanged
    {
        public ObservableCollection<Track> Tracks { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        private string _currentTrackName = "...";
        public string CurrentTrackName
        {
            get
            {
                return _currentTrackName;
            }
            set
            {
                _currentTrackName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentTrackName)));


            }
        }

        private int _totalDuration = 0;

        public int TotalDuration
        {
            get { return _totalDuration; }
            set
            {
                _totalDuration = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs (nameof(TotalDuration)));

            }
        }
        public MainWindow()
        {
            InitializeComponent();

            Tracks = new ObservableCollection<Track>
            {
                new Track("Dispatare Youth", "Santigld", 350),
                new Track("Melancholie", "Opfedolch", 345),
                new Track("Void in Blue", "Glare", 456)
            };

            this.DataContext = this;

            CalculateTotal();
        }

        private void CalculateTotal()
        {
            int sum = 0;

            foreach (Track track in Tracks)
            {
                sum += track.Duration;
            }

            TotalDuration = sum;
        }

        private void PlayBtn_Click(object? sender, RoutedEventArgs e)
        {
            if (TrackListBox.SelectedItem != null)
            {
                var selectedTrack = (Track)TrackListBox.SelectedItem;
                CurrentTrackName = selectedTrack.ToString();
            }
            else
            {
                CurrentTrackName = "Select a track!!";
            }
        }

        private void DelBtn_Click(object? sender, RoutedEventArgs e)
        {
            if (TrackListBox.SelectedItem != null)
            {
                var selectedTrack = (Track)TrackListBox.SelectedItem;
                Tracks.Remove(selectedTrack);
                CurrentTrackName = selectedTrack.DelTrack();

                CalculateTotal();
            }
            else
            {
                CurrentTrackName = "Select track for deleted!";
            }
        }
    }
}


