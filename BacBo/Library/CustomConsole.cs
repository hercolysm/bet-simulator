using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BacBo.Library
{
    internal class CustomConsole
    {
        public static int Delay = 0;

        public static void OverWrite(string Texto)
        {
            // Move o cursor para a posição inicial da linha
            Console.SetCursorPosition(0, Console.CursorTop);
            // Escreve a porcentagem na mesma linha
            Console.Write($"{Texto}");

            Thread.Sleep(Delay);
        }
    }
}
