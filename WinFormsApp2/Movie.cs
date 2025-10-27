using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp2
{
    public class Movie
    {
        public string Title { get; set; }
        public string Year { get; set; }
        public string Genre { get; set; }
        public string Director { get; set; }
        public string imdbRating { get; set; }
        public string Plot { get; set; }
        public string Poster { get; set; }      // "poster" || null || "N/A"
        public string Response { get; set; }

    }
}
