using MySql.Data.MySqlClient;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MovieProjekt
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        string connectionString = "server=localhost;database=moviesdb;uid=root;pwd=;port=3306;SslMode=Disabled";
        private List<Movie> movies = new List<Movie>();
        public MainWindow()
        {
            InitializeComponent();
            AdatokBetoltese();
            dg_filmek.ItemsSource = movies;
        }

        public void AdatokBetoltese()
        {
            movies.Clear();
            try
            {
                using (var connection = new MySqlConnection(connectionString))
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
            
        }
    }
}