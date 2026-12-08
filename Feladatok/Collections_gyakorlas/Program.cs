using System;

namespace Collections_gyakorlas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Gyumolcs alma = new Gyumolcs("alma", 0.4, "piros", 120);
            Gyumolcs korte = new Gyumolcs("korte", 0.3, "zöld", 120);
            Gyumolcs narancs = new Gyumolcs("narancs", 1.4, "narancssárga", 89);
            Gyumolcs banan = new Gyumolcs("banan", 0.8, "zöld", 45);
            Gyumolcs szilva = new Gyumolcs("szilva", 0.2, "piros", 100);

            List<Gyumolcs> gyumolcsok = new List<Gyumolcs>() { alma, korte, narancs, banan, szilva};

            #region Elso feladat - legnagyobb/legkisebb
            /*
                Írd ki minden gyümölcs nevét a gyumolcsok listából
                Keresd meg a legnehezebb gyümölcsöt és írd ki a nevét és súlyát
             */

            Console.WriteLine("\n-- Első feladat --");

            foreach(Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine(gyumolcs.Nev);
            }

            Gyumolcs legnehezebbGyumolcs = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if(gy.Suly > legnehezebbGyumolcs.Suly)
                {
                    legnehezebbGyumolcs = gy;
                }
            }

            Console.WriteLine($"Legnehezebb gyümölcs: {legnehezebbGyumolcs.Nev}, {legnehezebbGyumolcs.Suly}");



            /*
                Írd ki minden gyümölcs súlyát a gyumolcsok listából
                Keresd meg a legkonnyebb gyumolcsot és írd ki a nevét és súlyát
             */

            /*
                Írd ki minden gyümölcs nevét és árát a gyumolcsok listából 
                Keresd meg a legolcsóbb gyumolcsot és írd ki a nevét és az árát
             */

            Console.WriteLine("\n-- Második feladat --");

            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine($"Gyümölcs neve: {gyumolcs.Nev} - Ára: {gyumolcs.Ar} Ft");
            }

            Gyumolcs legolcsobbGyumolcs = gyumolcsok[0];
            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Ar > legolcsobbGyumolcs.Ar)
                {
                    legolcsobbGyumolcs = gy;
                }
            }
            Console.WriteLine($"Legdrágább gyümölcs: {legolcsobbGyumolcs.Nev}, {legolcsobbGyumolcs.Ar}");


            /*
                Írd ki minden gyümölcs nevét és árát a gyumolcsok listából
                Keresd meg a legdrágább gyumolcsot és írd ki a nevét és az árát
                Ha több gyümölcs is van, ami legdrágább, akkor írd ki mindegyik nevét + árát
             */

            Console.WriteLine("\n-- Harmadik feladat --");

            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine($"Gyümölcs neve: {gyumolcs.Nev} - Ára: {gyumolcs.Ar} Ft");
            }

            Gyumolcs legdragabbGyumolcs = gyumolcsok[0];
            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Ar > legdragabbGyumolcs.Ar)
                {
                    legdragabbGyumolcs = gy;
                }
            }
            Console.WriteLine($"Legdrágább gyümölcs: {legdragabbGyumolcs.Nev}, {legdragabbGyumolcs.Ar}");


            /*
                Írd ki minden gyümölcs nevét és súlyát a gyumolcsok listából
                Keresd meg a KÉT legkönyebb gyümölcsöt és írd ki a nveüket és súlyukat
             */

            Console.WriteLine("\n-- Negyedik feladat --");

            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine($"Gyülcs neve: {gyumolcs.Nev} - Súlya: {gyumolcs.Suly}");
            }

            Gyumolcs legkonnyebbGyumolcs = gyumolcsok[0];
            foreach (Gyumolcs gy in gyumolcsok)
            {
                if(gy.Suly < legkonnyebbGyumolcs.Suly)
                {
                    legkonnyebbGyumolcs = gy;
                }
            }
            Console.WriteLine($"Legkönnyebb gyümölcs: {legkonnyebbGyumolcs.Nev}, {legkonnyebbGyumolcs.Suly}");



            #endregion

            #region Masodik feladat - átlag számítás

            /*
             * Írd ki a gyümölcsök átlag súlyát
             */
            
            Console.WriteLine("\n-- Gyümölcsök átlagos súlya --");

            int gyumolcsokSzama = gyumolcsok.Count;
            double osszSuly = 0;

            foreach(Gyumolcs gy in gyumolcsok)
            {
                osszSuly += gy.Suly;    
            }
            double atlagSuly = osszSuly / gyumolcsokSzama;
            Console.WriteLine($"Gyümölcsök átlag súlya: {atlagSuly}");
            Console.WriteLine($"Gyümölcsök átlag súlya (kerekítve): {Math.Round(atlagSuly, 2)}");

            /*
             * Írd ki a gyümölcsök átlag árát
             */

            Console.WriteLine("\n-- Gyümölcsök átlagos ára --");

            int gyumolcsokSzama2 = gyumolcsok.Count;
            double osszAr = 0;

            foreach (Gyumolcs gy in gyumolcsok)
            {
                osszAr += gy.Ar;
            }
            double atlagAr = osszAr / gyumolcsokSzama2;
            Console.WriteLine($"Gyümölcsök átlag ára: {atlagAr}");
            Console.WriteLine($"Gyümölcsök átlag ára (kerekítve): {Math.Round(atlagAr, 2)}");

            /*
             * Írd ki a piros gyümölcsök átlag árát
             */

            Console.WriteLine("\n-- PIROS gyümölcsök átlagos ára --");

            int gyumolcsokSzama3 = gyumolcsok.Count;
            int PirosGyumolcsokSzama = 0;

            if (gyumolcsok[0].Szin == "piros")
            {
                PirosGyumolcsokSzama++;
            }

            double atlagPirosGyumolcsok = PirosGyumolcsokSzama / gyumolcsokSzama3;
            Console.WriteLine($"PIROS Gyümölcsök átlag db száma: {atlagPirosGyumolcsok}");
            Console.WriteLine($"PIROS Gyümölcsök átlag db száma (kerekítve): {Math.Round(atlagPirosGyumolcsok, 2)}");

            /*
             * Írd ki azon gyümölcsök átlag súlyát, amik 1.0 súly alatt vannak
             */

            #endregion

            #region Harmadik feladat - beépített metódusok

                /*

                * Hozz létre egy új gyümölcsöt

                * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie

                * Helyezd be a listában az utolsó előtti helyre

                * Írd ki, mi van a 4-es indexű helyen a listában (neve)

                */

                Gyumolcs kiwi = new Gyumolcs("kiwi", 0.3, "zöld", 56);

                bool kiwiBenneVane = gyumolcsok.Contains(kiwi);

                Console.WriteLine($"Benne van-e a kiwi: {kiwiBenneVane}");


                gyumolcsok.Insert(gyumolcsok.Count - 2, kiwi);

                Console.WriteLine($"Negyedik index gyümölcs neve: {gyumolcsok[4].Nev}");


                /*

                * Hozz létre egy új gyümölcsöt
                * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
                * Helyezd be a listában az utolsó helyre
                * Írd ki, mi van a 0 indexű helyen a listában
                * 
                */



                /* 

                * Helyezd be az utolsó helyre a banánt (hogy 2 banán legyena listában)
                * Írd ki, hogy mi a banán indexe

                */

                //IndexOf




                /* 

                * Írd ki a listában lévő gyümölcsök nevét
                * Töröld ki a banánt a listából
                * Írd ki a listában lévő gyümölcsök nevét

                */

                //Remove




                /* 

                * Add hozzá a banánt a listához
                * Írd ki a listában lévő gyümölcsök nevét
                * Töröld ki az utolsó indexen lévő gyümölcsöt a listából
                * Írd ki a listában lévő gyümölcsök nevét

                */

                //RemoveAt





                /*

                * Hozz létre 2 új gyümölcsöt, hozz létre egy új listát és helyezd bele a 2  gyümölcsöt.
                * Nézd meg mindkét listában, hogy benne van-e az 'alma' - az újban benne kell lennie, a régiben nem
                * Helyezd az új listát a régi végére
                * Írd ki, mi van a az utolsó és utolsó előtti indexű helyen a régi listában
                * 
                * Helyezd az új listát a régi listába megint, de most úgy, hogy a 2-es indexről kezdődve illeszd be


                */

            #endregion

            #region Negyedik feladat - dictionary kiírás

            Dictionary<string, Gyumolcs> kedvencGyumolcs = new Dictionary<string, Gyumolcs>()
            {
                ["béla"] = alma,
                ["jános"] = korte,
                ["géza"] = narancs,
                ["ildi"] = alma
            };

            /*
                Írd ki a kedvenc gyümölcs szótárban lévő összes ember nevét és a kedvenc gyümölcsük nevét
                Írd ki, hogy 'jános'-nak mi a kedvenc gyümölcse (a nevét)
                Változtasd meg 'jános' kedvenc gyümölcsét szilva-ra
             */

            /*
                Írd ki azoknak az embereknek a nevét, kedvenc gyümölcsének nevét és súlyát, akiknek a kedvenc gyümölcse 0.5 súly fölött van
                Írd ki, hogy mi 'géza a kedvenc gyümölcse (neve és súlya)
                Vedd fel 'ödön'-t a dictionary-be és legyen a kedvencs gyümölcse az alma
             */

            #endregion

            #region Otodik feladat - dictionary számolás

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos súlya
             */

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos ára
             */

            /*
                Írd ki a 'zöld' gyümölcsök átlagos árát és súlyát
             */

            /*
                Írd ki, hogy a dictionary-ben lévő gyümölcsök közül melyik a 2 legnehezebb
             */

            //NEGYEDIK kiegészítés:
 
            /*

                Írd ki azoknak az embereknek a nevét, kedvenc gyümölcsének nevét és súlyát, akiknek a kedvenc gyümölcse 0.5 súly fölött van

                Írd ki, hogy mi 'géza a kedvenc gyümölcse (neve és súlya)

                Vedd fel 'ödön'-t a dictionary-be és legyen a kedvencs gyümölcse az alma

            */
 
 
            /*

            * Írd ki azon emberek nevét , kedvenc gyümölcsének nevét, színét és árát

            * akik kedvenc gyümölcse 'piros' ÉS az ára 90 fölött van

            */
 
 
            /* !!!!! Az egészet egy for/foreach ciklussal oldd meg:

            * 

            * Azok az emberek, akiknek a kedvenc gyümölcse 'piros':

            *  - írd ki az ember nevét és a gyümölcs nevét és színét és súlyát

            * Azok az emberek, akinek a kedvenc gyümölcse 'zöld'

            *  - ha a gyümölcs súlya 0.5 alatt van: 

            *      -  írd ki az ember nevét és a gyümölcs nevét és színét és súlyát
            *  - ha a gyümölcs súlya 0.5 felett van: 

            *      -  írd ki az ember nevét és a gyümölcs nevét és színét és árát
            */
 
            foreach (KeyValuePair<string, Gyumolcs> kvp in kedvencGyumolcs)

            {

                string nev = kvp.Key;

                Gyumolcs kedvencGYumolcs = kvp.Value;

                Console.WriteLine($"{nev} kedvenc gyumolcse {kedvencGYumolcs.Nev}");

            }

            Gyumolcs janosGyumolcse = kedvencGyumolcs["jános"];

            Console.WriteLine($"János kedvenc gyümölcse: {janosGyumolcse.Nev}");

            kedvencGyumolcs["jános"] = szilva;

            Gyumolcs janosGyumolcse2 = kedvencGyumolcs["jános"];

            Console.WriteLine($"János kedvenc gyümölcse: {janosGyumolcse2.Nev}");


            #endregion

            #region Hatodik feladat - dictionary beépitett metódus
            #endregion

            #region Hetedik feladat - dictionary listával
            #endregion
        }
    }
}
