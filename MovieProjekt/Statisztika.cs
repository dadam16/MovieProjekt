using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls.Primitives;

namespace MovieProjekt
{
    internal class Statisztika
    {
        private readonly string connentionString;
        private List<Movie> movies = new List<Movie>();

        public Statisztika()
        {
            this.connentionString = "server=localhost;database=moviesdb;uid=root;pwd=;port=3306;SslMode=Disabled";
            movies = AdatokBetoltese();

            AtlagErtekeles();
            LegjobbFilm();
            Filmek2000Utan();
        }
        public List<Movie> AdatokBetoltese()
        {
            try
            {
                using (var connection = new MySqlConnection(connentionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM `movies`";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32("id");
                                string title = reader.GetString("title");
                                string genre = reader.GetString("genre");
                                int year = reader.GetInt32("year");
                                double rating = reader.GetDouble("rating");

                                Movie movie = new Movie(id, title, genre, year, rating);
                                movies.Add(movie);
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Adatbázis hiba" + ex.Message);
                Environment.Exit(1);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba történt" + ex.Message);
                Environment.Exit(1);
            }
            return movies;
        }
        public void AtlagErtekeles()
        {
            double osszeg = 0;
            foreach (var movie in movies)
            {
                osszeg += movie.Rating;
            }
            double atlag = osszeg / movies.Count;
            Console.WriteLine($"A filmek átlagos értékelése: {atlag:F2}");
        }

        public void LegjobbFilm()
        {
            Movie legobbFilm = null;
            foreach (var movie in movies)
            {
                if (legobbFilm == null || movie.Rating > legobbFilm.Rating)
                {
                    legobbFilm = movie;
                }
            }
            Console.WriteLine($"A legmagasabb értékelésű film:\nCím: {legobbFilm.Title}\nMegjelenés éve: {legobbFilm.Year}\nÉrtékelés: {legobbFilm.Rating:F2}");
        }
        public void Filmek2000Utan()
        {

            int filmek = movies.Count(m => m.Year > 2000);

            Console.WriteLine($"2000 után megjelent filmek száma: {filmek}");
        }


    }
}
