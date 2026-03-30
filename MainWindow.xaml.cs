using MovieManager.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace MovieManager {
    public partial class MainWindow : Window {
        public List<Movie> movies = new List<Movie>();

        public MainWindow() {
            InitializeComponent();

            LoadMoviesFromFile();
            UpdateMovieListDisplay();
        }

        private void LoadMoviesFromFile() {
            using (StreamReader reader = new StreamReader("movies.txt")) {
                string line;
                while ((line = reader.ReadLine()) != null) {
                    Movie movie = Movie.loadFromString(line);
                    movies.Add(movie);
                }
            }
        }

        public void SaveMoviesToFile() {
            using (StreamWriter writer = new StreamWriter("movies.txt")) {
                foreach (Movie movie in movies) {
                    writer.WriteLine(movie.Serilize());
                }
            }
        }

        public void UpdateMovieListDisplay() {
            int selectedIndex = MovieHolder.SelectedIndex;

            MovieHolder.Items.Clear();

            MovieHolder.SelectedIndex = selectedIndex;

            movies.ForEach(movie => {
                MovieHolder.Items.Add(movie.title);
            });
        }

        public void UpdateSelectedMovieInfoDisplay(Movie movie) {
            TitleLabel.Content = movie.title;
            DirectorLabel.Content = movie.directors;
            WriterLabel.Content = movie.writers;
            DateLabel.Content = movie.date;
            GenreLabel.Content = movie.genres;
            RatingLabel.Content = movie.rating;
        }

        private void CloseAppButton_Click(object sender, RoutedEventArgs e) {
            Application.Current.Shutdown();
        }

        private void OpenAddNewMovieItemMenu(object sender, RoutedEventArgs e) {
            MovieEditorWindow movieEditorWindow = new MovieEditorWindow(Movie.Empty());
            movieEditorWindow.Show();
        }

        private void OpenEditExistingMovieMenu(object sender, RoutedEventArgs e) {
            if (MovieHolder.SelectedItem == null) return;

            MovieEditorWindow movieEditorWindow = new MovieEditorWindow(movies[MovieHolder.SelectedIndex]);
            movieEditorWindow.Show();
        }

        private void DeleteExistingMovieFromList(object sender, RoutedEventArgs e) {
            if (MovieHolder.Items.Count == 0 || MovieHolder.SelectedItem == null) return;

            int selectedIndex = MovieHolder.SelectedIndex;
            MovieHolder.Items.Remove(MovieHolder.SelectedItem);

            MovieHolder.SelectedIndex = Math.Max(0, selectedIndex - 1);
        }

        private void LoadSelectedMovieInfo(object sender, SelectionChangedEventArgs e) {
            if (MovieHolder.SelectedItem == null) return;
            try {
                Movie movie = movies[MovieHolder.SelectedIndex];
                UpdateSelectedMovieInfoDisplay(movie);
            } 
            catch (Exception ex) {
                ChangeErrorInfoDisplayContent(ex.Message);
                Console.WriteLine($"Film info megjelenétési hiba! {MovieHolder.SelectedIndex}. {ex.Message}");
            }
        }

        public void ChangeErrorInfoDisplayContent(string info) {
            ErrorInfoDisplay.Content = info;
        }

        public void ResetErrorInfoDisplayContent() {
            ErrorInfoDisplay.Content = string.Empty;
        }
    }
}
