namespace ConsoleAppPuissanceAttaque
{
    internal class Program
    {
        static int PuissanceAttaque(int force, int arme)
        {
            return force * arme;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Veuillez entrer la force de l'attaque :");
            int force = int.Parse(Console.ReadLine());
            Console.WriteLine("Veuillez entrer la puissance de l'arme :");
            int arme = int.Parse(Console.ReadLine());
            int puissance = PuissanceAttaque(force, arme);
            Console.WriteLine("La puissance d'attaque est de : " + puissance);
        }
    }
}
