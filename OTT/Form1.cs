using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;



namespace OTT
{
    public partial class Form1 : Form
    {
        private readonly string apiKey = "17cd6cfba59a0e7256ef44c96f511f01";

        public Form1()
        {

            InitializeComponent();

            flpTrending.BackColor = Color.Transparent;
            flpRecommended.BackColor = Color.Transparent;

        }

        private async Task<List<string>> FetchTrendingPosters()
        {
            using (var http = new HttpClient())
            {
                string endpoint = "https://api.themoviedb.org/3/trending/movie/week?api_key=17cd6cfba59a0e7256ef44c96f511f01";
                var json = await http.GetStringAsync(endpoint);

                var data = JsonConvert.DeserializeObject<TmdbResponse>(json);

                List<string> posters = new List<string>();
                string baseUrl = "https://image.tmdb.org/t/p/w500";

                foreach (var movie in data.results)
                {
                    if (!string.IsNullOrEmpty(movie.poster_path))
                        posters.Add(baseUrl + movie.poster_path);
                }

                return posters;
            }
        }

        private async Task<List<string>> FetchPopularPosters()
        {
            using (var http = new HttpClient())
            {
                string endpoint = $"https://api.themoviedb.org/3/movie/popular?api_key={apiKey}";
                var json = await http.GetStringAsync(endpoint);

                var data = JsonConvert.DeserializeObject<TmdbResponse>(json);

                List<string> posters = new List<string>();
                string baseUrl = "https://image.tmdb.org/t/p/w500";

                foreach (var movie in data.results)
                {
                    if (!string.IsNullOrEmpty(movie.poster_path))
                        posters.Add(baseUrl + movie.poster_path);
                }

                return posters;
            }
        }


        private async void Form1_Load(object sender, EventArgs e)
        {
            System.Net.ServicePointManager.SecurityProtocol =
            System.Net.SecurityProtocolType.Tls12 |
            System.Net.SecurityProtocolType.Tls11 |
            System.Net.SecurityProtocolType.Tls;


            System.Net.ServicePointManager.SecurityProtocol =
                System.Net.SecurityProtocolType.Tls12 |
                System.Net.SecurityProtocolType.Tls11 |
                System.Net.SecurityProtocolType.Tls;

            // Load trending
            var trending = await FetchTrendingPosters();
            foreach (var url in trending)
            {
                PictureBox pb = new PictureBox();
                pb.Size = new Size(100, 150);
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                pb.Margin = new Padding(10);
                pb.LoadAsync(url);
                flpTrending.Controls.Add(pb);
            }

            // Load recommended
            var recommended = await FetchPopularPosters();
            foreach (var url in recommended)
            {
                PictureBox pb = new PictureBox();
                pb.Size = new Size(100, 150);
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                pb.Margin = new Padding(10);
                pb.LoadAsync(url);
                flpRecommended.Controls.Add(pb);
            }
        }




        private void lblRecommended_Click(object sender, EventArgs e)
        {

        }

        private void flpRecommended_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    public class TmdbMovie
    {
        public string title { get; set; }
        public string poster_path { get; set; }
    }

    public class TmdbResponse
    {
        public List<TmdbMovie> results { get; set; }
    }


}
