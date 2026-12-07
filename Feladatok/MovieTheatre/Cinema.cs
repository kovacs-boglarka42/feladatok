using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTheatre
{
    internal class Cinema
    {
        public string Name { get; private set; }    
        public int NrOfRooms
        {
            get
            {
                return NrOfRooms;
            }
            set
            {
                if (value < 0)
                {
                    NrOfRooms = value;
                }
            }
        }

        public List<Movie> Movies { get; set; }

        public Cinema(string name, int nrOfRooms)
        {
            Name = name;
            NrOfRooms = nrOfRooms;
            Movies = new List<Movie>();
            Screenings = new Dictionary<int, Movie>();
        }

        public Cinema(string name, int nrOfRooms, Movie movie)
        {
            Name = name;
            Movie movies = movie;
            NrOfRooms = nrOfRooms;
            Movies = new List<Movie>();
            Screenings = new Dictionary<int, Movie>();
        }

        public Dictionary<int, Movie>Screenings { get; set; }
        
        

        public void AddMovie (Movie movie)
        {
            Movies.Add(movie);
        }
    }
}
