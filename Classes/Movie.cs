using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieManager.Classes {
    public class Movie {
        public string title;
        public string directors;
        public string writers;
        public string date;
        public string genres;
        public double rating;

        public Movie() {
            this.title = string.Empty;
            this.directors = string.Empty;
            this.writers = string.Empty;
            this.date = string.Empty;
            this.genres = string.Empty;
            this.rating = 0;
        }

        public Movie(string title, string directors, string writers, string date, string genres, double rating) {
            this.title = title;
            this.directors = directors;
            this.writers = writers;
            this.date = date;
            this.genres = genres;
            this.rating = rating;
        }

        public static Movie loadFromString(string str) {
            Movie movie = new Movie();

            try {
                string[] strings = str.Split(';');
                movie.title = strings[0];
                movie.directors = strings[1];
                movie.writers = strings[2];
                movie.date = strings[3];
                movie.genres = strings[4];
                movie.rating = double.Parse(strings[5], CultureInfo.InvariantCulture);
            }
            catch (Exception ex) {
                Console.WriteLine($"Probléma egy film adatbetöltésével: {str}. {ex.Message}");
            }

            return movie;
        }

        public override string ToString() {
            return $"Cím: {title}, Megjelenési dátum: {date} Rendezők: {directors}, Írók: {writers}, Műfajok: {genres}, Értékelés: {rating}";
        }

        public string Serilize() {
            return $"{title};{date};{directors};{writers};{genres};{rating}";
        }

        public static Movie Empty() {
            return new Movie();
        }
    }
}
