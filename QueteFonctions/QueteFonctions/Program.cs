namespace QueteFonctions
{
    internal class Program
    {
    static int ExpérrienceRecquise(int niveau)

        {
            int resultat = (20 * niveau * niveau) + (30 * niveau) + 50;
            return resultat;
        
        }
       
        static void Main(string[] args)
        {
            int niveau_utilisateur = 0;
            Console.WriteLine("C'est quoi ton niveau");
            niveau_utilisateur = int.Parse(Console.ReadLine());

            Console.WriteLine(ExpérrienceRecquise(niveau_utilisateur));

        }
    }
}
