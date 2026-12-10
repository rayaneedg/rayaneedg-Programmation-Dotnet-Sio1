namespace ConsoleAppProcédure_AfficherBlason
{
    internal class Program
    {
        static string AfficherBlason(string prenom, string nom)
        {
            return $"Blason de {prenom[0]} {nom[0]}";
        }

        static void Main(string[] args)
        {
            Console.WriteLine("quelle est votre prénom ?");
            string prenom = Console.ReadLine();

            Console.WriteLine("quel est votre nom ?");
            string nom = Console.ReadLine();

            string blason = AfficherBlason(prenom, nom);
            Console.WriteLine(blason);
        }
    }
}
