namespace es20._10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("inserire il path del file");
            string path = Console.ReadLine();
            while (!File.Exists(path))
            {
                Console.WriteLine("path non valido, reinserire il path del file");
                path = Console.ReadLine();
            }
            string[] lines = File.ReadAllLines(path);
           foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
        }
    }
}
