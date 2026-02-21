namespace Uzleti_Arbeivtel;
class Program
{
    public static int honap = 12;
    public static int uzletek = 10;
    public static int[,] franchise = new int[honap,uzletek];
    // public static int[] osszegzes = new int[honap];
    public static Random random = new Random();

    static void Feltoltes()
    {
        for (int i = 0; i < franchise.GetLength(0); i++)
        {
            for (int j = 0; j < franchise.GetLength(1); j++)
            {
                franchise[i, j] = random.Next(300000,1100000);
            }
        }
    }

    static void Szamolas()
    {
        int Index = 0;
        int legnagyobb = 0;
        
        for (int i = 0; i < franchise.GetLength(1); i++)
        {
            int osszeg = 0;    
            for (int j = 0; j < franchise.GetLength(0); j++)
            {
                osszeg += franchise[j, i];
            }
            if (osszeg > legnagyobb)
            {
                legnagyobb = osszeg;
                Index = i;
            }
        }

        Console.WriteLine($"A legprofitálobb bolt indexe: {Index+1} | Éves keresette: {legnagyobb}FT");
        legnagyobb = 0;
        Index = 0;
        for (int i = 0; i < franchise.GetLength(0); i++)
        {
            for (int j = 0; j < franchise.GetLength(1); j++)
            {
                if ( franchise[i,j] > legnagyobb)
                {
                    legnagyobb = franchise[i,j];
                    Index = i;
                }
            }

        }

        Console.WriteLine($"A legprofitálobb hónap: {Index+1}| {legnagyobb} FT-ot szerzett.");
        
        
    }
    
    static void Main(string[] args)
    {
        Feltoltes();
        Szamolas();
    }
}