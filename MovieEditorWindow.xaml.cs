using MovieManager.Classes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MovieManager {
    public partial class MovieEditorWindow : Window {
        private Movie movie;
        private bool editing = false;

        public MovieEditorWindow(Movie _movie) {
            InitializeComponent();

            this.movie = _movie;

            if (movie.title != Movie.Empty().title) {
                editing = true;
                LoadExistingMovieInfoForEditing();
            }
        }

        private void LoadExistingMovieInfoForEditing() {
            TitleInput.Text = movie.title;
            DirectorInput.Text = movie.directors;
            WriterInput.Text = movie.writers;
            DateInput.Text = movie.date;
            GenreInput.Text = movie.genres;
            RatingInput.Text = movie.rating.ToString(CultureInfo.InvariantCulture);
        }

        private void BackFromEditingWindow(object sender, RoutedEventArgs e) {
            this.Close();
        }

        private void DoneMovieEditingButtonClick(object sender, RoutedEventArgs e) {
            try {
                MainWindow main = (MainWindow)Application.Current.MainWindow;

                Console.WriteLine(editing);

                try {
                    movie.title = TitleInput.Text;
                    movie.directors = DirectorInput.Text;
                    movie.writers = WriterInput.Text;
                    movie.genres = GenreInput.Text;
                    movie.date = DateInput.Text;
                    movie.rating = double.Parse(RatingInput.Text, CultureInfo.InvariantCulture);

                    main.ResetErrorInfoDisplayContent();
                } catch (Exception ex2) {
                    main.ChangeErrorInfoDisplayContent(ex2.Message);
                    Console.WriteLine($"Hiba az adatok formázásánál! {ex2.Message}");
                }

                if (editing) {
                    main.movies[main.MovieHolder.SelectedIndex] = movie;
                } else {
                    main.movies.Add(movie);
                    this.Close();
                }

                main.UpdateMovieListDisplay();
                main.UpdateSelectedMovieInfoDisplay(movie);
                main.SaveMoviesToFile();

            }
            catch (Exception ex) {
                Console.WriteLine($"Hiba a főablak elérésénél! {ex.Message}");
            }
        }
    }
}
