using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private readonly string apiKey = "843d1c13";
        private readonly HttpClient client = new HttpClient();
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string title = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Введіть назву");
                return;
            }

            string url = $"http://www.omdbapi.com/?t={title}&apikey={apiKey}&plot=full";
            string link = $"https://static.wikia.nocookie.net/gensin-impact/images/7/7f/NPC_Columbina.png/revision/latest?cb=20250925124052";


            try
            {
                string json = await client.GetStringAsync(url);
                var movie = JsonConvert.DeserializeObject<Movie>(json);

                if(movie.Response == "False")
                {
                    MessageBox.Show("Фільм не знайдено");
                    return;
                }

                lbName.Text = $"Назва: {movie.Title}";
                lbYear.Text = $"Рік виходу: {movie.Year}";
                lbGenre.Text = $"Жанр: {movie.Genre}";
                lbDirector.Text = $"Режисер: {movie.Director}";
                lbRating.Text = $"Рейтинг: {movie.imdbRating}";
                txtPlot.Text = movie.Plot;

                if (!string.IsNullOrEmpty(movie.Poster) && movie.Poster != "N/A")
                {
                    picPoster.Load(movie.Poster);
                }
                else
                {
                    picPoster.Load(link);
                }

            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }




        }
    }


}
