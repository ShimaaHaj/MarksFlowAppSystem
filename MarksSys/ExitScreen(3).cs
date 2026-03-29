using System;

namespace MarksSys
{
    internal partial class Program
    {




        /// <summary>
        /// 
        /// </summary>
        static void RunExitScreen()
        {
            ExitAffect();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// 
        /// </summary>
        static void ExitAffect()
        {
            for (int i = 0; i < 3; i++)
            {
                PrintAppTitle();
                Signature();

                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.Write("\tExiting");
                Console.ForegroundColor = ConsoleColor.White;
                TypeWriterEffect("...", 1200);
            }

            Console.WriteLine("\n\n\n\n\n\n\n");
            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// 
        /// </summary>
        static void LogOutAffect()
        {
            for (int i = 0; i < 2; i++)
            {
                PrintAppTitle();
                Signature();

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("\tLogging out");
                Console.ForegroundColor = ConsoleColor.White;
                TypeWriterEffect("...", 700);
            }

            Console.WriteLine("\n\n\n\n\n\n\n\n\n\n\n");
        }

        /// <summary>
        /// 
        /// </summary>
        static void ClearAllTempFiles()
        {
            string tmpSubFile = "TmpSub.txt";
            string tmpStuFile = "TmpStu.txt";
            string tmpMrkFile = "TmpMrk.txt";

            string[] files =
            {
                tmpSubFile,
                tmpStuFile,
                tmpMrkFile
            };

            for (int i = 0; i < files.Length; i++)
                ClearTempFile(files[i]);
        }
























        /// <summary>
        /// 
        /// </summary>
        static void Signature()
        {
            Console.Write("\tDeveloped by: ");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("shimaa");
            Console.ResetColor();
            Console.WriteLine(".");
            Console.WriteLine("\tEducator & Software Developer.");
            Console.WriteLine("");
        }
    }
}
