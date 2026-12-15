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

            bool jatek = true;
            int lovesek = 0;
            int talalatok = 0;
            int megmaradtAknak = aknakSzama;

            void Terkep()
            {
                for (int i = 0; i < sorok; i++)
                {
                    for (int j = 0; j < oszlopok; j++)
                    {
                        if (map[i, j] == 2) Console.Write("X ");      // Eltalált akna
                        else if (map[i, j] == 3) Console.Write("O "); // Mellélövés (üres mező)
                        else Console.Write(". ");                     // Még nem lőtt mező
                    }
                    Console.WriteLine();
                }
            }

            void Allapot()
            {
                double hatekonysag = 0;
                if (lovesek > 0)
                {
                    hatekonysag = 100.0 * talalatok / lovesek;
                }
                Console.WriteLine("Lövések száma: " + lovesek);
                Console.WriteLine("Megmaradt aknák: " + megmaradtAknak);
                Console.WriteLine("Hatékonyság: " + hatekonysag.ToString("F2") + "%");
                Console.WriteLine();
            }

            Console.Clear();
            Allapot();
            Terkep();

            while (jatek)
            {
                int lovesX = 0;
                int lovesY = 0;
                string beolvasas;

                while (true)
                {
                    Console.Write("Lövés oszlopa: ");
                    beolvasas = Console.ReadLine();
                    if (beolvasas.ToLower() == "exit")
                    {
                        jatek = false;
                        break;
                    }
                    if (beolvasas.ToLower() == "map")
                    {
                        Console.Clear();
                        Allapot();
                        Terkep();
                        continue;
                    }
                    lovesX = Convert.ToInt32(beolvasas);
                    if (lovesX >= 1 && lovesX <= oszlopok) break;
                    Console.WriteLine("Hibás oszlop!");
                }

                if (!jatek) break;

                while (true)
                {
                    Console.Write("Lövés sora: ");
                    beolvasas = Console.ReadLine();
                    if (beolvasas.ToLower() == "exit")
                    {
                        jatek = false;
                        break;
                    }
                    if (beolvasas.ToLower() == "map")
                    {
                        Console.Clear();
                        Allapot();
                        Terkep();
                        continue;
                    }
                    lovesY = Convert.ToInt32(beolvasas);
                    if (lovesY >= 1 && lovesY <= sorok) break;
                    Console.WriteLine("Hibás sor!");
                }

                if (!jatek) break;

                int x = lovesX - 1;
                int y = lovesY - 1;
                lovesek++;

                Console.Clear(); // Először töröljük a képernyőt, hogy utána látszódjon az eredmény

                if (map[y, x] == 1)
                {
                    Console.WriteLine("Találat! Az akna semlegesítve.");
                    map[y, x] = 2;
                    talalatok++;
                    megmaradtAknak--;
                }
                else if (map[y, x] == 2 || map[y, x] == 3)
                {
                    Console.WriteLine("Ezt a mezőt már meglőtted!");
                }
                else
                {
                    map[y, x] = 3; // <-- EZ A LÉNYEG: megjelöli a mellélövést a térképen
                    Console.WriteLine("Üres mező.");
                    bool vanAkna = false;

                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            if (dx != 0 || dy != 0)
                            {
                                int celY = y + dy;
                                int celX = x + dx;
                                if (celY >= 0 && celY < sorok && celX >= 0 && celX < oszlopok)
                                {
                                    if (map[celY, celX] == 1)
                                    {
                                        vanAkna = true;
                                        if (dy == -1 && dx == 0) Console.WriteLine("Akna északra.");
                                        else if (dy == 1 && dx == 0) Console.WriteLine("Akna délre.");
                                        else if (dy == 0 && dx == 1) Console.WriteLine("Akna keletre.");
                                        else if (dy == 0 && dx == -1) Console.WriteLine("Akna nyugatra.");
                                        else if (dy == -1 && dx == 1) Console.WriteLine("Akna északkeletre.");
                                        else if (dy == -1 && dx == -1) Console.WriteLine("Akna északnyugatra.");
                                        else if (dy == 1 && dx == 1) Console.WriteLine("Akna délkeletre.");
                                        else if (dy == 1 && dx == -1) Console.WriteLine("Akna délnyugatra.");
                                    }
                                }
                            }
                        }
                    }

                    if (vanAkna == false)
                    {
                        Console.WriteLine("A vizsgált mezőkön nincs akna.");
                    }
                }

                Console.WriteLine();
                Allapot();
                Terkep();

                if (megmaradtAknak == 0)
                {
                    Console.WriteLine("\nGratulálok! Minden aknát semlegesítettél!");
                    jatek = false;
                }
            }
        }
    }
 }