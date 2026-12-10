namespace ConsoleAppFonction_TagJoueur
{
    internal class Program
    {
        static string TagJoueur(string pseudo, string classe, string serveur)
        {
            return $"{pseudo}.{classe}@{serveur}";
        }



        static void Main(string[] args)
        {
            Console.WriteLine("quelle est votre pseudo ?");
            string pseudo = Console.ReadLine();
            Console.WriteLine("quelle est votre classe ?");
            string classe = Console.ReadLine();
            Console.WriteLine("quelle est votre serveur ?");
            string serveur = Console.ReadLine();
            Console.WriteLine("Quelle est votre tag ?");
            Console.WriteLine("Votre tag est :"+TagJoueur(pseudo,classe, serveur));
            string tag = Console.ReadLine();
            Console.WriteLine(TagJoueur(pseudo, classe, serveur));
        }
    }
}
