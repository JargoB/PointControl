using System.Threading.Channels;

namespace PointControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Mis on punktisumma?");
            string sisend = Console.ReadLine();
            int punktid = int.Parse(sisend);
            if (punktid >= 50)
            {
                Console.WriteLine("Arvestatud.");
            }
            else
            {
                Console.WriteLine("Harjuta veel.");
            }
        }
    }
}
