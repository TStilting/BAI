using System;
using System.Collections;
using System.Collections.Generic;


namespace BAI
{
    public class BAI_Afteken1
    {
        private const string BASE27CIJFERS = "-ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        // ***************
        // * OPGAVE 1a/b *
        // ***************
        public static UInt64 Opg1aDecodeBase27(string base27getal)
        {
            // *** IMPLEMENTATION HERE *** //

            /* Zuja: voeg nog wat nuttige commentaar toe, 
            bijv. variabele uitleg, wat de loop doet, etc. */

            // Zuja: een dictionary is hiet niet nodig, daardoor is je code minder efficiënt.
            // Code aanpassen zodat je geen dictionary gebruikt.


            // Resultaat van de berekening van base-27 naar base-10
            UInt64 result = 0;
            foreach (char c in base27getal)
            {
                // Zoek de index van het teken direct in de string BASE27CIJFERS
                int waarde = BASE27CIJFERS.IndexOf(c);

                // Zuja: dit kan ook met een string, dus is Dictionary niet nodig.
                if (waarde == -1)
                    // Zuja: heel goed dat je een exceptie gooit bij een ongeldig teken.
                    throw new ArgumentException($"Ongeldig teken '{c}' in base-27 getal.");
                result = result * 27 + (UInt64)waarde;
            }
            return result;
        }
        public static string Opg1bEncodeBase27(UInt64 base10getal)
        {
            // *** IMPLEMENTATION HERE *** //

            /* Zuja: voeg nog wat nuttige commentaar toe, 
            bijv. variabele uitleg, wat de loop doet, etc. */
            
                        
            if (base10getal == 0)
                return BASE27CIJFERS[0].ToString();

            // Zuja: Stack is hier niet nodig en maakt je code minder efficient, je kunt ook een string gebruiken.
            // Bouw resultaat op met een StringBuilder(efficiënter dan Stack of string concatenatie)
            var sb = new System.Text.StringBuilder();

            while (base10getal > 0)
            {
                UInt64 rest = base10getal % 27;
                base10getal /= 27;
                // Zuja: hier geef je eigenlijk al aan hoe je dit in een string zou kunnen verwerken.
                // Voeg het corresponderende teken toe (maar in omgekeerde volgorde)
                sb.Insert(0, BASE27CIJFERS[(int)rest]);
            }

            return sb.ToString();
        }

        // ***************
        // * OPGAVE 2a/b *
        // ***************
        public static Stack<UInt64> Opdr2aWoordStack(List<string> woorden)
        {
            // *** IMPLEMENTATION HERE *** //
            Stack<UInt64> stack = new Stack<UInt64>();

            foreach (string woord in woorden)
            {
                UInt64 waarde = Opg1aDecodeBase27(woord);
                stack.Push(waarde);
            }

            return stack;
        }
        public static Queue<string> Opdr2bKorteWoordenQueue(Stack<UInt64> woordstack)
        {
            // *** IMPLEMENTATION HERE *** //
            Queue<string> queue = new Queue<string>();

            while (woordstack.Count > 0)
            {
                UInt64 waarde = woordstack.Pop();
                string woord = Opg1bEncodeBase27(waarde);

                if (woord.Length <= 3)
                {
                    queue.Enqueue(woord);
                }
            }

            return queue;
        }

        static void Main(string[] args)
        {
            Console.WriteLine();
            Console.WriteLine("=== Opdracht 1a : Decode base-27 ===");
            Console.WriteLine($"BAI    => {Opg1aDecodeBase27("BAI")}");         // 1494
            Console.WriteLine($"HBO-ICT => {Opg1aDecodeBase27("HBO-ICT")}");    // 3136040003
            Console.WriteLine($"BINGO  => {Opg1aDecodeBase27("BINGO")}");       // 1250439
            Console.WriteLine();

            Console.WriteLine();
            Console.WriteLine("=== Opdracht 1b : Encode base-27 ===");
            Console.WriteLine($"1494       => {Opg1bEncodeBase27(1494)}");          // "BAI"
            Console.WriteLine($"3136040003 => {Opg1bEncodeBase27(3136040003)}");    // "HBO-ICT"
            Console.WriteLine($"1250439   => {Opg1bEncodeBase27(1250439)}");        // BINGO
            Console.WriteLine();

            Console.WriteLine("=== Opdracht 2 : Stack / Queue - korte woorden ===");
            string[] woordarray = {"CONCEPT", "OK", "BLAUW", "TOEN", "IS",
                "HBOICT", "GEEL", "DIT", "GOED", "NIEUW"};
            List<string> woorden = new List<string>(woordarray);
            Stack<UInt64> stack = Opdr2aWoordStack(woorden);
            Queue<string> queue = Opdr2bKorteWoordenQueue(stack);

            foreach (string kortwoord in queue)
            {
                Console.Write(kortwoord + " ");                             // Zou "DIT IS OK" moeten opleveren
            }
            Console.WriteLine();
        }
    }
}
