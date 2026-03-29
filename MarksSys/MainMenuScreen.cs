using System;
using System.Threading;

namespace MarksSys
{
    internal partial class Program
    {




        /// <summary>
        /// 
        /// </summary>
        static void RunMainMenuScreen(string teacherID)
        {
            string choice = GetMainMenuChoice(teacherID);
            GoTo_MainMenuItem_AfterSelectedOption(choice, teacherID);
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// 
        /// </summary>
        static void PrintTeacherDetails(string teacherID)
        {
            int rightColumn = 80;

            //teacher: [0]=ID  [1]=Name  [2]=Class  [3]=SubjectsCount  [4]=StudentsCount
            string[] teacher = GetData(teacherID, "Teachers.txt");


            PrintAppTitle();

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t\tSigned in as: ");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.Write($"Mr.{teacher[1]}");
            Console.CursorLeft = rightColumn;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Total Subjects: ");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"{teacher[3]}");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t\tClass Name: ");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.Write($"{teacher[2]}");
            Console.CursorLeft = rightColumn;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Total Students: ");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"{teacher[4]}");

            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;

            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// 
        /// </summary>
        static void PrintMainMenu(ConsoleColor menuTitleColor, string choice)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.ForegroundColor = menuTitleColor;
            Console.WriteLine("\t\tMain Menu");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");




            PrintMainMenuItemWithColor("A", "Show All Marks", choice);
            PrintMainMenuItemWithColor("B", "Student Transcript", choice);
            PrintMainMenuItemWithColor("C", "Subject Marks", choice);
            PrintMainMenuItemWithColor("D", "Best Student in Subject", choice);
            PrintMainMenuItemWithColor("E", "Update Student-Subject Mark", choice);
            PrintMainMenuItemWithColor("F", "Add Subjects Names", choice);
            PrintMainMenuItemWithColor("G", "Add Students Names", choice);
            PrintMainMenuItemWithColor("H", "Add Students Marks", choice);
            PrintMainMenuItemWithColor("I", "Save All", choice);
            PrintMainMenuItemWithColor("Q", "Quit", choice);

            Console.ResetColor();
        }

        /// <summary>
        /// 
        /// </summary>
        static void PrintMainMenuItemWithColor(string OptionLetter, string text, string choice)
        {
            if (choice == OptionLetter)
                Console.ForegroundColor = ConsoleColor.Green;  
            else
                Console.ForegroundColor = ConsoleColor.White;    

            Console.WriteLine($"\t{OptionLetter}. {text}");
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// 
        /// </summary>
        static string GetMainMenuChoice(string teacherID)
        {
            string choice = "";

            PrintTeacherDetails(teacherID);
            PrintMainMenu(ConsoleColor.White, choice);

            Console.ForegroundColor = ConsoleColor.Yellow;
            choice = Console.ReadLine().ToUpper();

            while (true)
            {
                if (choice == "A" || choice == "B" || choice == "C" ||
                    choice == "D" || choice == "E" || choice == "F" ||
                    choice == "G" || choice == "H" || choice == "I" ||
                    choice == "Q")
                {
                    PrintTeacherDetails(teacherID);
                    PrintMainMenu(ConsoleColor.Green, choice);
                    Thread.Sleep(1500);
                    return choice;  
                }

                Console.Beep();
                PrintTeacherDetails(teacherID);
                PrintMainMenu(ConsoleColor.Red, choice);
                Console.ForegroundColor = ConsoleColor.Yellow;
                choice = Console.ReadLine().ToUpper();
            }
        }
























        /// <summary>
        /// 
        /// </summary>
        static void GoTo_MainMenuItem_AfterSelectedOption(string choice, string teacherID)
        {
            switch (choice)
            {
                case "A":
                    ShowAllMarks(teacherID);
                    break;

                case "B":
                    StudentTranscript(teacherID);
                    break;

                case "C":
                    SubjectMarks(teacherID);
                    break;

                case "D":
                    BestStudentInSubject(teacherID);
                    break;

                case "E":
                    UpdateStudentSubjectMark(teacherID);
                    break;

                case "F":
                    AddSubjectsNames(teacherID);
                    break;

                case "G":
                    AddStudentsNames(teacherID);
                    break;

                case "H":
                    AddStudentsMarks(teacherID);
                    break;

                case "I":
                    SaveAll(teacherID);
                    break;

                case "Q":
                    Quit(teacherID);
                    break;
            }
        }
    }
}
