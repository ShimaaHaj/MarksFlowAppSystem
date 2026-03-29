using System;
using System.Text;

namespace MarksSys
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            LoadFiles();
            RunWelcomeScreen();
        }
    }
}
