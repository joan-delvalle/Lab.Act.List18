using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> originalWords = new List<string>();
                List<string> modifiedWords = new List<string>();

                Console.Write("How many words do you want to enter? ");
                int count;
                while (!int.TryParse(Console.ReadLine(), out count) || count <= 0)
                {
                    Console.Write("Invalid input. Enter a positive number: ");
                }

                for (int i = 0; i < count; i++)
                {
                    Console.Write($"Enter word {i + 1}: ");
                    string word = Console.ReadLine();
                    originalWords.Add(word);

                    string modified = "";
                    foreach (char c in word)
                    {
                        if ("aeiouAEIOU".Contains(c))
                            modified += '*';
                        else
                            modified += c;
                    }
                    modifiedWords.Add(modified);
                }

                Console.WriteLine("\n Vowel Replacement Result ");
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine($"Original: {originalWords[i]}  →  Modified: {modifiedWords[i]}");
                }
            
        }



    }
}

