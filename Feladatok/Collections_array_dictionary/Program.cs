namespace Collections_array_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int[] dailyVisitors = { 120, 180, 150, 240, 300 };

            for (int i = 0;  i < dailyVisitors.Length; i++)
            {
                Console.WriteLine(dailyVisitors[i]);
            }
            Console.WriteLine();

            Console.WriteLine(dailyVisitors.Sum());
            Console.WriteLine(dailyVisitors.Average());
            Console.WriteLine();

            Dinosaur[] dinosaur = new Dinosaur[]
            {
                new Dinosaur("Rex", 12, 8000, true),
                new Dinosaur("Blue", 5, 150, true),
                new Dinosaur("Leafy", 20, 6000, false),
                new Dinosaur("Spike", 15, 4000, false),
                new Dinosaur("Tiny", 2, 3, true),
                new Dinosaur("Thunder", 30, 25000, false)
            };

            Console.WriteLine(dinosaur.Length);
            Console.WriteLine(dinosaur[0].Name);
            Console.WriteLine(dinosaur[dinosaur.Length - 1].Name);
            Console.WriteLine();

            int isCarnivore = 0;
            for(int i = 0; i < dinosaur.Length; i++)
            {
                if (dinosaur[i].IsCarnivore == true)
                {
                    isCarnivore++;
                }
            }

            int heavyDino = 0;
            for (int i = 0; i < dinosaur.Length; i++)
            {
                if (dinosaur[i].Weight >= 1000)
                {
                    heavyDino++;
                    Console.WriteLine(dinosaur[i].Name);
                }
            }
            Console.WriteLine();

           


        }
    }
}
