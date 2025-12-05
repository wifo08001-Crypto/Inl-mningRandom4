using System;
using System.ComponentModel.DataAnnotations;
namespace InlämningRandom4
{
    class Program
    {
        static void Main(string[] args)
        {
            Random slump = new Random();
            int varje = 0;
            int medel;
            Console.WriteLine("Hur många dagar vill du simulera?");
            int antal = int.Parse(Console.ReadLine());

            for (int i = 0; i < antal; i++)
            {
                int grad = slump.Next(-20, 40);
                Console.WriteLine($"Det är {grad} grader idag.");
                varje += grad;
            }
            medel = varje / antal;
            Console.WriteLine($"Medelvärdet av alla dagars temperaturer är {medel}");
        }
    }
}