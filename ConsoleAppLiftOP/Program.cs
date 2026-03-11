using System.Runtime.CompilerServices;

namespace ConsoleAppLiftOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //A földszint 3-as indexű
            byte[] torony = new byte[143];
            Random rnd = new Random();
            for (int szintSzama = 0; szintSzama < torony.Length; szintSzama++)
            {
                torony[szintSzama] = (byte)rnd.Next(51);
            }


            List<int> megallok = new();
            megallok.Add(0);
            megallok.Add(90);
            megallok.Add(140);
            Lift gyors = new Lift(50, megallok);

            Lift parkolo = new Lift(50, new List<int>() { -3, -2, -1, 0 });

            Lift also, felso;

            megallok.Clear();
            for (int i = 0; i <= 90; i++)
            {
                megallok.Add(i);
            }
            also = new Lift(16, megallok);

            felso = new Lift(16, 90, 139);

            for (int szintSzama = 0; szintSzama < 4; szintSzama++)
            {
                Console.WriteLine($"{szintSzama - 3}. szinten lévő látszám: {torony[szintSzama]}");
            }

            for (int szintSzama = -3; szintSzama <= -1; szintSzama++)
            {
                while (torony[szintSzama + 3] > 0)
                {
                    parkolo.Menj(szintSzama);
                    if (torony[szintSzama + 3] > parkolo.MaximumLetszam)
                    {
                        parkolo.Beszall(parkolo.MaximumLetszam);
                        torony[szintSzama + 3] -= parkolo.MaximumLetszam;
                    }
                    else
                    {
                        parkolo.Beszall(torony[szintSzama + 3]);
                        torony[szintSzama + 3] = 0;
                    }
                    parkolo.Menj(0);
                    torony[3] += parkolo.HanyanVannakBenne;
                    parkolo.MindKiszal();
                }
            }

            for (int szintSzama = 0; szintSzama < 4; szintSzama++)
            {
                Console.WriteLine($"{szintSzama - 3}. szinten lévő látszám: {torony[szintSzama]}");
            }
            LiftAllapotKiirasa(gyors);
            LiftAllapotKiirasa(parkolo);

        }


        private static void LiftAllapotKiirasa(Lift lift)
        {
            Console.WriteLine(new string('─', 120));
            Console.WriteLine($"A lift most:{lift.AktualisSzint} szinten van");
            Console.WriteLine($"A lift befogadóképessége:{lift.MaximumLetszam} fő.");
            Console.WriteLine($"A liftben most:{lift.HanyanVannakBenne} fő van.");
            Console.WriteLine($"A lift megállói:{lift.MegallokString()}");
        }
    }
}
