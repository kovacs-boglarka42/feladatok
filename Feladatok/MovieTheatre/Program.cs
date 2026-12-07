namespace MovieTheatre
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Movie action1 = new Movie("Action 1", 110, 2026);
            Movie action2 = new Movie("Action 2", 139, 2026);

            Movie comedy1 = new Movie("Comedy 1", 123, 2026);
            Movie comedy2 = new Movie("Comedy 2", 98, 1994);
            Movie historical1 = new Movie("Historical 1", 76, 2000);

            Cinema puskas = new Cinema("Puskas", 4);
            puskas. AddMovie(action1);
            puskas.AddMovie(action2);
            puskas.AddMovie(comedy1);
            puskas.AddMovie(comedy2);
            puskas.AddMovie(historical1);

            Console.WriteLine(puskas.Movies.Count);
            Console.WriteLine(puskas.Movies.Contains(action1));
            Console.WriteLine(puskas.Movies[2].Title);
            Movie sciFi1 = new Movie("Sci-Fi 1", 148, 2024);
            puskas.Movies.Insert(2, sciFi1);
            Console.WriteLine(puskas.Movies[2].Title);
            Console.WriteLine(puskas.Movies[3].Title);
            Console.WriteLine();


            int maxh = 0;
            int maxi = 0;
            int length = 0;

            int jelenglegLeghosszabbFilm = puskas.Movies[0].Length;
            Movie longestMovie = puskas.Movies[0];

            for (int i = 0; i < puskas.Movies.Count; i++)
            {

                if(puskas.Movies[i].Length > jelenglegLeghosszabbFilm)
                {
                    jelenglegLeghosszabbFilm = puskas.Movies[i].Length;
                    longestMovie = puskas.Movies[i];
                }

                int lengthact = puskas.Movies[i].Length;
                length += lengthact;

                if (lengthact > maxh)
                {
                    maxh = lengthact;
                    maxi = i;
                }
            }

            Console.WriteLine(longestMovie.Title);
            Console.WriteLine(longestMovie.Length);
            Console.WriteLine(puskas.Movies.IndexOf(longestMovie));
            Console.WriteLine(length);
            

            puskas.Screenings[1] = action1;
            puskas.Screenings[2] = comedy2;
            puskas.Screenings[3] = sciFi1;
            puskas.Screenings[4] = comedy1;

            Console.WriteLine(puskas.Screenings.Count);
            bool existRoom2 = puskas.Screenings.ContainsKey(2);
            Console.WriteLine(existRoom2);
            Console.WriteLine();

            if(existRoom2)
            {
                Console.WriteLine(puskas.Screenings[2].Title);
            }



        }
    }
}
