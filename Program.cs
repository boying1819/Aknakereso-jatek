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

            int lovesek = 0;
            int talalatok = 0;
            int megmaradtAknak = aknakSzama;
            bool jatek = true;


            while (jatek)
            {
                Console.Write("Lövés oszlopa: ");
                int lovesX = Convert.ToInt32(Console.ReadLine());

                Console.Write("Lövés sora: ");
                int lovesY = Convert.ToInt32(Console.ReadLine());

                if (lovesX >= 1 && lovesX <= oszlopok &&
                    lovesY >= 1 && lovesY <= sorok)
                {
                    int x = lovesX - 1;
                    int y = lovesY - 1;

                    lovesek++;

                    if (map[y, x] == 1)
                    {
                        Console.WriteLine("Találat! Az akna semlegesítve.");

                        map[y, x] = 2;
                        talalatok++;
                        megmaradtAknak--;
                    }
                    else if (map[y, x] == 2)
                    {
                        Console.WriteLine("Ezt az aknát már eltalálta!");
                    }
                    else if (map[y, x] == 3)
                    {
                        Console.WriteLine("Erre a mezőre már lőtt!");
                    }
                    else
                    {
                        Console.WriteLine("Üres mező.");
                        map[y, x] = 3;

                        bool vanAkna = false;

                        for (int dy = -1; dy <= 1; dy++)
                        {
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                if (dx != 0 || dy != 0)
                                {
                                    int celY = y + dy;
                                    int celX = x + dx;

                                    if (celY >= 0 && celY < sorok &&
                                        celX >= 0 && celX < oszlopok)
                                    {
                                        if (map[celY, celX] == 1)
                                        {
                                            vanAkna = true;

                                            if (dy == -1 && dx == 0)
                                                Console.WriteLine("Akna északra.");

                                            else if (dy == 1 && dx == 0)
                                                Console.WriteLine("Akna délre.");

                                            else if (dy == 0 && dx == 1)
                                                Console.WriteLine("Akna keletre.");

                                            else if (dy == 0 && dx == -1)
                                                Console.WriteLine("Akna nyugatra.");

                                            else if (dy == -1 && dx == 1)
                                                Console.WriteLine("Akna északkeletre.");

                                            else if (dy == -1 && dx == -1)
                                                Console.WriteLine("Akna északnyugatra.");

                                            else if (dy == 1 && dx == 1)
                                                Console.WriteLine("Akna délkeletre.");

                                            else if (dy == 1 && dx == -1)
                                                Console.WriteLine("Akna délnyugatra.");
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

                    // Térkép kiírása
                    Console.WriteLine();

                    for (int i = 0; i < sorok; i++)
                    {
                        for (int j = 0; j < oszlopok; j++)
                        {
                            if (map[i, j] == 2)
                                Console.Write("X ");
                            else if (map[i, j] == 3)
                                Console.Write("o ");
                            else
                                Console.Write(". ");
                        }

                        Console.WriteLine();
                    }

                    // Győzelem ellenőrzése
                    if (megmaradtAknak == 0)
                    {
                        Console.WriteLine("Gratulálok! Minden aknát semlegesítettél!");
                        jatek = false;
                    }
                }
                else
                {
                    Console.WriteLine("Hibás koordináta!");
                }
            }

        }
    }
}