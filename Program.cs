namespace Aknakereso
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oszlopok;
            Console.Write("Adja meg az oszlopok számát[5-70]: ");
            oszlopok = Convert.ToInt32(Console.ReadLine());

            while (oszlopok < 5 || oszlopok > 70)
            {
                Console.Write("Hibás! Adja meg újra az oszlopok számát: ");
                oszlopok = Convert.ToInt32(Console.ReadLine());
            }

            int sorok;
            Console.Write("Adja meg a sorok számát[5-20]: ");
            sorok = Convert.ToInt32(Console.ReadLine());

            while (sorok < 5 || sorok > 20)
            {
                Console.Write("Hibás! Adja meg újra a sorok számát: ");
                sorok = Convert.ToInt32(Console.ReadLine());
            }

            int maxAknak = (sorok * oszlopok) / 10;

            int aknakSzama;
            Console.WriteLine("Elhelyezhető aknák száma: 1 - " + maxAknak);
            Console.Write("Aknák száma: ");
            aknakSzama = Convert.ToInt32(Console.ReadLine());

            while (aknakSzama < 1 || aknakSzama > maxAknak)
            {
                Console.Write("Hibás! Adja meg újra az aknák számát: ");
                aknakSzama = Convert.ToInt32(Console.ReadLine());    
            }

            int[,] map = new int[sorok, oszlopok];

            Random vel = new Random();

            int elhelyezettAknak = 0;
            while (elhelyezettAknak < aknakSzama)
            {
                int sor = vel.Next(sorok);
                int oszlop = vel.Next(oszlopok);

                if (map[sor, oszlop] == 0)
                {
                    map[sor, oszlop] = 1;
                    elhelyezettAknak++;
                }
            }

            Console.WriteLine();
            for (int i = 0; i < sorok; i++)
            {
                for (int j = 0; j < oszlopok; j++)
                {
                    if (map[i, j] == 1)
                    {
                        Console.Write("O");
                    }
                    else
                    {
                        Console.Write("*");
                    }
                }
                Console.WriteLine();
            }
            //Lövéseket kell megcsináni.
        }
    }
}