using System;
using System.IO;
using System.Threading;

namespace MarksSys
{
    internal partial class Program
    {



        // ============================================================================
        // A) دوال ادارة عرض علامات الطلاب
        // ============================================================================
        /*بداية*/


        /// <summary>
        /// عرض جميع علامات طلاب الصف:
        /// تحميل بيانات العلامات،
        /// ثم عرضها إن وُجدت،
        /// أو إظهار رسالة تنبيه في حال عدم توفرها.
        /// </summary>
        static void ShowAllMarks(string teacherID)
        {
            string[,] marks = GetStudentsMarksData(teacherID);

            if (marks == null)
            {
                PrintMarksNotFoundMessage(teacherID);
            }
            else
            {
                PrintAllMarks(teacherID, marks);
            }

            Console.ReadKey();
            RunMainMenuScreen(teacherID);
        }

        /// <summary>
        /// عرض رسالة تنبيه بعدم توفر علامات الطلاب،
        /// مع توجيه المستخدم لإدخال العلامات أولاً
        /// أو التأكد من حفظ البيانات.
        /// </summary>
        static void PrintMarksNotFoundMessage(string teacherID)
        {
            PrintTeacherDetails(teacherID);

            Console.WriteLine("\n\n\n\n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\tWarning!!!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\tNo student marks found for your class,");
            Console.WriteLine("\tPlease add students marks first.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\tOR ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Make sure the data has been saved...");

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\n\n\n\t\t\t\t\t\t\t\t\t\t\tOperation cancelled...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

            Console.ResetColor();
        }

        /// <summary>
        /// عرض جدول جميع علامات الطلاب لكل المواد،
        /// بشكل منسق داخل شاشة عرض العلامات.
        /// </summary>
        static void PrintAllMarks(string teacherID, string[,] marks)
        {
            string[] subjects = GetSubjectsNamesData(teacherID);

            int studentsCount = marks.GetLength(0);
            int subjectsCount = marks.GetLength(1) - 1;
            int firstSubjectCol = 38;
            int subjectWidth = 10;


            PrintTeacherDetails(teacherID);
            Console.WriteLine("\t\n\n\n\n\n\n");



            // Header
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t  #  ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("| ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("     Student");
            Console.ForegroundColor = ConsoleColor.DarkYellow;

            //سطر اسماء المواد وعنوان كل عمود
            for (int col = 0; col < subjectsCount; col++)
            {
                Console.CursorLeft = firstSubjectCol + (col * subjectWidth);
                Console.Write(subjects[col + 1]);
            }
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\t-----|---");

            for (int i = 0; i <= subjectsCount + 1; i++)
            {
                Console.Write("----------");
            }
            Console.WriteLine();




            // الاسطر التي تحتوي على علامات الطلاب والعلامات
            for (int row = 0; row < studentsCount; row++)
            {
                // اسم الطالب
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"\t  {row + 1}. ");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("|");
                //Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write($"      {marks[row, 0]}");


                // العلامات
                Console.ForegroundColor = ConsoleColor.DarkGray;

                for (int col = 0; col < subjectsCount; col++)
                {
                    Console.CursorLeft = firstSubjectCol + (col * subjectWidth);
                    Console.Write($" {marks[row, col + 1]} ");
                }

                Console.WriteLine();
            }

            Console.WriteLine("\t     |");
            Console.ResetColor();



            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n\t\t\t\t\t\t\t\t\t\t\tAll Students Marks...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

            Console.ResetColor();
        }

        // ============================================================================
        // A) دوال ادارة عرض علامات الطلاب
        // ============================================================================
        /*نهاية*/




































































        //
        // ============================================================================
        // B) دوال ادارة عرض شهادات الطلاب
        // ============================================================================
        /*بداية*/


        /// <summary>
        /// عرض شهادة طالب محدد:
        /// اختيار الطالب برقم الجلوس،
        /// ثم حساب معدله،
        /// وعرض سجل علاماته الكامل.
        /// </summary>
        static void StudentTranscript(string teacherID)
        {
            string[] studentsNames = GetStudentNamesData(teacherID);
            string[,] marks = GetStudentsMarksData(teacherID);

            if (marks == null)
            {
                PrintMarksNotFoundMessage(teacherID);
            }
            else
            {
                PrintStudentTranscriptList(teacherID, ConsoleColor.White, studentsNames);
                int seatNumber = ReadValidatedStudentSeatNumber(teacherID, studentsNames);
                double avg = CalculateStudentAverage(marks, seatNumber);
                PrintStudentTranscriptResult(teacherID, marks, studentsNames, seatNumber, avg);
            }

            Console.ReadKey();
            RunMainMenuScreen(teacherID);
        }

        /// <summary>
        /// عرض قائمة أسماء الطلاب
        /// لاختيار الطالب المطلوب عرض شهادته.
        /// </summary>
        static void PrintStudentTranscriptList(string teacherID, ConsoleColor color, string[] studentsNames)
        {
            PrintTeacherDetails(teacherID);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t   Student Transcript");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = color;
            Console.Write("\tNote");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(": Student names may repeat.");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\tSelect a student by,");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\tSeat number ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("To view the student's full school record.\n");

            for (int i = 1; i < studentsNames.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"\t{i}. ");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(studentsNames[i]);
            }

            Console.ResetColor();
        }

        /// <summary>
        /// قراءة رقم جلوس الطالب والتحقق من صحته،
        /// ثم إرجاع الرقم المحدد بعد التأكيد.
        /// </summary>
        static int ReadValidatedStudentSeatNumber(string teacherID, string[] studentsNames)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            string input = Console.ReadLine();
            Console.ResetColor();

            while (true)
            {
                int seatNumber;

                if (int.TryParse(input, out seatNumber))
                {
                    if (seatNumber >= 1 && seatNumber <= studentsNames.Length - 1)
                        return seatNumber;
                }

                Console.Beep();
                PrintStudentTranscriptList(teacherID, ConsoleColor.Red, studentsNames);

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                input = Console.ReadLine();
                Console.ResetColor();
            }
        }

        /// <summary>
        /// حساب معدل الطالب
        /// اعتمادًا على جميع علاماته في المواد.
        /// </summary>
        static double CalculateStudentAverage(string[,] marks, int studentRow)
        {
            double sum = 0;
            int subjectsCount = 0;

            for (int col = 1; col < marks.GetLength(1); col++)
            {
                sum += double.Parse(marks[studentRow - 1, col]);
                subjectsCount++;
            }

            double average = sum / subjectsCount;
            return average;

        }

        /// <summary>
        /// عرض جدول شهادة الطالب المختار
        /// مع إبراز المعدل النهائي داخل الجدول.
        /// </summary>
        static void PrintStudentTranscriptResult(
            string teacherID,
            string[,] marks,
            string[] studentsNames,
            int selectedSeatNumber,
            double average)
        {
            string[] subjects = GetSubjectsNamesData(teacherID);

            int studentsCount = marks.GetLength(0);
            int subjectsCount = marks.GetLength(1) - 1;

            int firstSubjectCol = 38;
            int subjectWidth = 10;
            int averageCol = firstSubjectCol + (subjectsCount * subjectWidth);


            PrintTeacherDetails(teacherID);
            Console.WriteLine("\t\n\n\n\n\n\n");


            // Header
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t  #  ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("| ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("     Student");
            Console.ForegroundColor = ConsoleColor.DarkYellow;

            // Subject names
            for (int col = 0; col < subjectsCount; col++)
            {
                Console.CursorLeft = firstSubjectCol + (col * subjectWidth);
                Console.Write(subjects[col + 1]);
            }

            // Average title
            Console.CursorLeft = averageCol;
            Console.Write("Average");

            Console.WriteLine();


            // Divider line
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\t-----|---");

            for (int i = 0; i <= subjectsCount + 2; i++)
            {
                Console.Write("----------");
            }

            Console.WriteLine();


            // Students rows
            for (int row = 0; row < studentsCount; row++)
            {
                bool isSelected = (row + 1 == selectedSeatNumber);

                // number + indicator
                Console.ForegroundColor = ConsoleColor.White;

                if (isSelected)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write($"       ➜ ");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write($" {row + 1}. ");
                }
                else
                    Console.Write($"\t  {row + 1}. ");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("|");

                // student name
                if (isSelected)
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                else
                    Console.ForegroundColor = ConsoleColor.DarkGray;

                Console.Write($"      {studentsNames[row + 1]}");


                // marks
                for (int col = 0; col < subjectsCount; col++)
                {
                    Console.CursorLeft = firstSubjectCol + (col * subjectWidth);
                    Console.Write($" {marks[row, col + 1]} ");
                }



                // average only for selected student
                if (isSelected)
                {
                    Console.CursorLeft = averageCol;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($" {average:F2} ");
                }

                Console.WriteLine();
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\t     |");
            Console.ResetColor();


            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n\t\t\t\t\t\t\t\t\t\t\tStudent Transcript...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

            Console.ResetColor();
        }

        // ============================================================================
        // B) دوال ادارة عرض شهادات الطلاب
        // ============================================================================
        /*نهاية*/



































































        // ============================================================================
        // C) دوال ادارة عرض علامات مادة معينة للطلاب
        // ============================================================================
        /*بداية*/


        /// <summary>
        /// عرض علامات مادة محددة:
        /// اختيار المادة،
        /// ثم عرض علامات جميع الطلاب فيها.
        /// </summary>
        static void SubjectMarks(string teacherID)
        {
            string[] subjectsNames = GetSubjectsNamesData(teacherID);
            string[,] marks = GetStudentsMarksData(teacherID);

            if (marks == null)
            {
                PrintMarksNotFoundMessage(teacherID);
            }
            else
            {
                PrintSubjectMarksList(teacherID, ConsoleColor.White, subjectsNames);
                int selectedSubjectNumber = ReadValidatedSubjectNumber(teacherID, subjectsNames);
                PrintSubjectMarksResult(teacherID, marks, subjectsNames, selectedSubjectNumber);
            }

            Console.ReadKey();
            RunMainMenuScreen(teacherID);
        }

        //
        static void PrintSubjectMarksList(string teacherID, ConsoleColor color, string[] subjectsNames)
        {
            PrintTeacherDetails(teacherID);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t     Subject Marks");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = color;
            Console.Write("\tNote");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(": Marks are shown per subject. ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Select a subject by,");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\tSubject number ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("To view all students' marks for that subject.\n");


            for (int i = 1; i < subjectsNames.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"\t{i}. ");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(subjectsNames[i]);
            }

            Console.ResetColor();
        }

        //
        static int ReadValidatedSubjectNumber(string teacherID, string[] subjectsNames)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            string input = Console.ReadLine();
            Console.ResetColor();

            while (true)
            {
                int subjectNumber;

                if (int.TryParse(input, out subjectNumber))
                {
                    if (subjectNumber >= 1 && subjectNumber <= subjectsNames.Length - 1)
                        return subjectNumber;
                }

                Console.Beep();
                PrintSubjectMarksList(teacherID, ConsoleColor.Red, subjectsNames);

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                input = Console.ReadLine();
                Console.ResetColor();
            }
        }

        //
        static void PrintSubjectMarksResult(
            string teacherID,
            string[,] marks,
            string[] subjectsNames,
            int selectedSubjectNumber)
        {
            int studentsCount = marks.GetLength(0);
            int subjectsCount = marks.GetLength(1) - 1;

            int firstSubjectCol = 38;
            int subjectWidth = 10;
            int selectedSubjectCol = firstSubjectCol + ((selectedSubjectNumber - 1) * subjectWidth);


            PrintTeacherDetails(teacherID);
            Console.WriteLine("\t\n\n\n\n");


            // مؤشر أعلى المادة المختارة
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.CursorLeft = selectedSubjectCol + 1;
            Console.Write("↓\n\n");


            // Header
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t  #  ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("| ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("     Student");

            for (int col = 0; col < subjectsCount; col++)
            {
                Console.CursorLeft = firstSubjectCol + (col * subjectWidth);
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write(subjectsNames[col + 1]);
            }

            Console.WriteLine();


            // Divider
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\t-----|---");

            for (int i = 0; i <= subjectsCount + 1; i++)
            {
                Console.Write("----------");
            }

            Console.WriteLine();


            // Rows
            for (int row = 0; row < studentsCount; row++)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"\t  {row + 1}. ");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("|");
                Console.Write($"      {marks[row, 0]}");


                for (int col = 0; col < subjectsCount; col++)
                {
                    Console.CursorLeft = firstSubjectCol + (col * subjectWidth);

                    if (col + 1 == selectedSubjectNumber)
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                    else
                        Console.ForegroundColor = ConsoleColor.DarkGray;

                    Console.Write($" {marks[row, col + 1]} ");
                }

                Console.WriteLine();
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\t     |");
            Console.ResetColor();


            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n\t\t\t\t\t\t\t\t\t\t\tSubject Marks...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

            Console.ResetColor();
        }

        // ============================================================================
        // C) دوال ادارة عرض علامات مادة معينة للطلاب
        // ============================================================================
        /*نهاية*/




































































        // ============================================================================
        // D) دوال ادارة عرض افضل طالب في مادة معينة
        // ============================================================================
        /*بداية*/


        //
        static void BestStudentInSubject(string teacherID)
        {
            string[] subjectsNames = GetSubjectsNamesData(teacherID);
            string[,] marks = GetStudentsMarksData(teacherID);

            if (marks == null)
            {
                PrintMarksNotFoundMessage(teacherID);
            }
            else
            {
                PrintBestStudentInSubjectList(teacherID, ConsoleColor.White, subjectsNames);
                int selectedSubjectNumber = ReadValidatedSubjectSeatNumber(teacherID, subjectsNames);
                int bestStudentSeatNumber = GetBestStudentSeatNumberInSubject(marks, selectedSubjectNumber);
                PrintBestStudentInSubjectResult(teacherID, marks, subjectsNames, selectedSubjectNumber, bestStudentSeatNumber);
            }

            Console.ReadKey();
            RunMainMenuScreen(teacherID);
        }

        //
        static void PrintBestStudentInSubjectList(string teacherID, ConsoleColor color, string[] subjectsNames)
        {
            PrintTeacherDetails(teacherID);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t-----------------------------");
            Console.WriteLine("\t   Best Student In Subject");
            Console.WriteLine("\t-----------------------------\n\n");

            Console.ForegroundColor = color;
            Console.Write("\tNote");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(": Each subject has one top student. ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Select a subject by,");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\tSubject number ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("To view the best student in that subject.\n");


            for (int i = 1; i < subjectsNames.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"\t{i}. ");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(subjectsNames[i]);
            }

            Console.ResetColor();
        }

        //
        static int ReadValidatedSubjectSeatNumber(string teacherID, string[] subjectsNames)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            string input = Console.ReadLine();
            Console.ResetColor();

            while (true)
            {
                int subjectNumber;

                if (int.TryParse(input, out subjectNumber))
                {
                    if (subjectNumber >= 1 && subjectNumber <= subjectsNames.Length - 1)
                        return subjectNumber;
                }

                Console.Beep();
                PrintBestStudentInSubjectList(teacherID, ConsoleColor.Red, subjectsNames);

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                input = Console.ReadLine();
                Console.ResetColor();
            }
        }

        //
        static int GetBestStudentSeatNumberInSubject(string[,] marks, int selectedSubjectNumber)
        {
            int bestStudentRow = 0;
            double highestMark = double.Parse(marks[0, selectedSubjectNumber]);

            for (int row = 1; row < marks.GetLength(0); row++)
            {
                double currentMark = double.Parse(marks[row, selectedSubjectNumber]);

                if (currentMark > highestMark)
                {
                    highestMark = currentMark;
                    bestStudentRow = row;
                }
            }

            return bestStudentRow;
        }

        //
        static void PrintBestStudentInSubjectResult(
            string teacherID,
            string[,] marks,
            string[] subjectsNames,
            int selectedSubjectNumber,
            int bestStudentRow)
        {
            int studentsCount = marks.GetLength(0);
            int subjectsCount = marks.GetLength(1) - 1;

            int firstSubjectCol = 38;
            int subjectWidth = 10;
            int selectedSubjectCol = firstSubjectCol + ((selectedSubjectNumber - 1) * subjectWidth);

            string bestStudentName = marks[bestStudentRow, 0];
            string bestStudentMark = marks[bestStudentRow, selectedSubjectNumber];


            PrintTeacherDetails(teacherID);
            Console.WriteLine("\t\n\n\n\n");


            // Arrow above selected subject
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.CursorLeft = selectedSubjectCol + 1;
            Console.Write("↓\n\n");


            // Header
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t  #  ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("| ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("     Student");
            Console.ForegroundColor = ConsoleColor.DarkYellow;

            for (int col = 0; col < subjectsCount; col++)
            {
                Console.CursorLeft = firstSubjectCol + (col * subjectWidth);
                Console.Write(subjectsNames[col + 1]);
            }
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\t-----|---");

            for (int i = 0; i <= subjectsCount + 1; i++)
            {
                Console.Write("----------");
            }
            Console.WriteLine();


            // Rows
            for (int row = 0; row < studentsCount; row++)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"\t  {row + 1}. ");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("|");

                if (row == bestStudentRow)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write($"    [ ");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write($"{marks[row, 0]}");
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write($" ]");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write($"      {marks[row, 0]}");
                }

                for (int col = 0; col < subjectsCount; col++)
                {
                    Console.CursorLeft = firstSubjectCol + (col * subjectWidth);

                    if (row == bestStudentRow && col + 1 == selectedSubjectNumber)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write($" {marks[row, col + 1]} ");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write($" {marks[row, col + 1]} ");
                    }
                }

                Console.WriteLine();
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\t     |");
            Console.ResetColor();


            // Summary
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n\n\t\t\t\t\t\t\t\t\t\t\tBest Student in Subject...");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

            Console.ResetColor();
        }

        // ============================================================================
        // D) دوال ادارة عرض افضل طالب في مادة معينة
        // ============================================================================
        /*نهاية*/



































































        // ============================================================================
        // E) دوال ادارة تحديث علامة طالب في مادة معينة
        // ============================================================================
        /*بداية*/


        //
        static void UpdateStudentSubjectMark(string teacherID)
        {
            string[] subjectsNames = GetSubjectsNamesData(teacherID);
            string[] studentsNames = GetStudentNamesData(teacherID);
            string[,] marks = GetStudentsMarksData(teacherID);

            if (marks == null)
            {
                PrintMarksNotFoundMessage(teacherID);
            }
            else
            {
                PrintSubjectsNamesForMarkUpdate(teacherID, ConsoleColor.White, subjectsNames);

                int selectedSubjectNumber = ReadValidatedSubjectNumberForMarkUpdate(teacherID, subjectsNames);
                string subjectName = subjectsNames[selectedSubjectNumber];
                PrintStudentsNamesForMarkUpdate(teacherID, ConsoleColor.White, studentsNames, subjectName);

                int selectedStudentSeatNumber = ReadValidatedStudentSeatNumberForMarkUpdate(teacherID, studentsNames, subjectName);
                string currentMark = GetStudentSubjectMark(marks, selectedStudentSeatNumber, selectedSubjectNumber);

                int studentsCount = studentsNames.Length;
                string studentName = studentsNames[selectedStudentSeatNumber];
                PrintMarkUpdateTarget(teacherID, selectedStudentSeatNumber, studentsCount, subjectName, studentName, currentMark, ConsoleColor.White);
                string newMark = ReadValidatedNewStudentSubjectMark(teacherID, selectedStudentSeatNumber, studentsCount, subjectName, studentName, currentMark);
                
                UpdateStudentSubjectMarkInTempFile(teacherID, marks, selectedStudentSeatNumber, selectedSubjectNumber, newMark);
            }

            Console.ReadKey();
            RunMainMenuScreen(teacherID);
        }

        //
        static void PrintSubjectsNamesForMarkUpdate(string teacherID, ConsoleColor color, string[] subjectsNames)
        {
            PrintTeacherDetails(teacherID);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t  Update Student Mark");
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = color;
            Console.Write("\tNote");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(": Marks can be updated for each subject. ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Select a subject by,");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\tSubject number ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("To update a student's mark in that subject.\n");


            for (int i = 1; i < subjectsNames.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"\t{i}. ");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(subjectsNames[i]);
            }

            Console.ResetColor();
        }

        //
        static int ReadValidatedSubjectNumberForMarkUpdate(string teacherID, string[] subjectsNames)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            string input = Console.ReadLine();
            Console.ResetColor();

            while (true)
            {
                int subjectNumber;

                if (int.TryParse(input, out subjectNumber))
                {
                    if (subjectNumber >= 1 && subjectNumber <= subjectsNames.Length - 1)
                        return subjectNumber;
                }

                Console.Beep();
                PrintSubjectsNamesForMarkUpdate(teacherID, ConsoleColor.Red, subjectsNames);

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                input = Console.ReadLine();
                Console.ResetColor();
            }
        }

        //
        static void PrintStudentsNamesForMarkUpdate(string teacherID, ConsoleColor color, string[] studentsNames, string subjectName)
        {
            PrintTeacherDetails(teacherID);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t  Update Student Mark");
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = color;
            Console.Write("\tNote");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(": Student names may repeat.");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\tSelect a student by,");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\tSeat number ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("To update the mark in ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("*");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{subjectName}");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($" subject.\n");

            for (int i = 1; i < studentsNames.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"\t{i}. ");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(studentsNames[i]);
            }

            Console.ResetColor();
        }

        //
        static int ReadValidatedStudentSeatNumberForMarkUpdate(string teacherID, string[] studentsNames, string subjectName)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            string input = Console.ReadLine();
            Console.ResetColor();

            while (true)
            {
                int seatNumber;

                if (int.TryParse(input, out seatNumber))
                {
                    if (seatNumber >= 1 && seatNumber <= studentsNames.Length - 1)
                        return seatNumber;
                }

                Console.Beep();
                PrintStudentsNamesForMarkUpdate(teacherID, ConsoleColor.Red, studentsNames, subjectName);

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                input = Console.ReadLine();
                Console.ResetColor();
            }
        }

        //
        static string GetStudentSubjectMark(string[,] marks, int studentRow, int subjectCol)
        {
            return marks[studentRow - 1, subjectCol];
        }

        //
        static void PrintMarkUpdateTarget(
            string teacherID,
            int seatNumber,
            int studentsCount,
            string subjectName,
            string studentName,
            string currentMark,
            ConsoleColor color)
        {
            PrintTeacherDetails(teacherID);

            int leftColumn = 8;
            int middleColumn = 32;


            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t  Update Student Mark");
            Console.WriteLine("\t------------------------\n");


            Console.ForegroundColor = color;
            Console.Write("\tNote");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(": Marks can be Update directly.");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Enter a new mark,");
            Console.Write("\tTo Replace the current mark. ");
            Console.WriteLine($"The mark must be between 0 and 100.\n\n\n");


            // Row 1
            Console.CursorLeft = leftColumn;
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Student Name: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(studentName);

            Console.CursorLeft = middleColumn;
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("|    Subject Name: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{subjectName} ");
            Console.WriteLine();

            // Row 2
            Console.CursorLeft = leftColumn;
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Student Seat: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{seatNumber} ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"Of {studentsCount - 1}");

            Console.CursorLeft = middleColumn;
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("|    Current Mark: ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write($"{currentMark} ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("to ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("0-100\n");

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\tUpdated: ");

            Console.ResetColor();
        }

        //
        static string ReadValidatedNewStudentSubjectMark(
            string teacherID,
            int seatNumber,
            int studentsCount,
            string subjectName,
            string studentName,
            string currentMark)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            string mark = Console.ReadLine();

            while (!IsValid_Mark(mark))
            {
                Console.Beep();

                PrintMarkUpdateTarget(
                    teacherID,
                    seatNumber,
                    studentsCount,
                    subjectName,
                    studentName,
                    currentMark,
                    ConsoleColor.Red
                );

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                mark = Console.ReadLine();
            }


            Moment("");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"\n\n\t\t\t\t\t\t\t\t\t\tUpdated Successfully! ");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"(temporary)");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\t\t\t\t\t\t\t\t\t\t<<< Go.Back");
            Console.ResetColor();

            return mark;
        }

        //
        static void UpdateStudentSubjectMarkInTempFile(
            string teacherID,
            string[,] marks,
            int selectedStudentSeatNumber,
            int selectedSubjectNumber,
            string newMark)
        {
            // تحديث العلامة داخل المصفوفة
            marks[selectedStudentSeatNumber - 1, selectedSubjectNumber] = newMark;

            // تفريغ الملف المؤقت قبل إعادة الحفظ
            ClearTempFile("TmpMrk.txt");

            // حفظ المصفوفة المعدلة كاملة في الملف المؤقت
            SetMarksData(teacherID, "TmpMrk.txt", marks);
        }

        // ============================================================================
        // E) دوال ادارة تحديث علامة طالب في مادة معينة
        // ============================================================================
        /*نهاية*/



































































        // ============================================================================
        // F) دوال ادارة ادخال اسماء المواد
        // ============================================================================
        /*بداية*/


        //
        static void AddSubjectsNames(string teacherID)
        {
            //teacher: [0]=ID  [1]=Name  [2]=Class  [3]=SubjectsCount  [4]=StudentsCount
            string[] teacher = GetData(teacherID, "Teachers.txt");
            int SubjectsCount = int.Parse(teacher[3]);

            string[] subjectsNames = GetSubjectsNamesData(teacherID);


            if (subjectsNames != null)
            {
                PrintTeacherDetails(teacherID);
                PrintSubjectsSetupCompleted(subjectsNames);
            }
            else
            {
                PrintTeacherDetails(teacherID);
                PrintSubjectsSetupNotCompleted(SubjectsCount);
                subjectsNames = ReadValidatedSubjectsNames(SubjectsCount, teacherID);
                SaveSubjectsTempData(teacherID, subjectsNames);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n\n\t\t\t\t\t\t\t\t\t\t\tsubjects setup completed...");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

                Console.ReadKey();
                Console.ResetColor();
            }

            RunMainMenuScreen(teacherID);
        }

        //
        static string[] GetSubjectsNamesData(string teacherID)
        {
            string[] savedData = GetData(teacherID, "Subjects.txt");
            if (savedData != null)
                return savedData;

            string[] tempData = GetData(teacherID, "TmpSub.txt");
            if (tempData != null)
                return tempData;


            return null;
        }

        //
        static void PrintSubjectsNames(string[] subjects)
        {
            Console.WriteLine();

            for (int i = 1; i < subjects.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"\t{i}. ");

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine(subjects[i]);
            }

            Console.ResetColor();
        }

        //
        static string[] ReadValidatedSubjectsNames(int subjectsCount, string teacherID)
        {
            string[] subjects = new string[subjectsCount];
            Console.WriteLine();

            for (int i = 0; i < subjectsCount; i++)
            {
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write($"\t{i + 1}. ");

                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    string subName = Console.ReadLine();

                    if (IsValid_SubjectName(subName))
                    {
                        subjects[i] = subName;
                        break;
                    }
                    else
                    {
                        Console.Beep();

                        PrintTeacherDetails(teacherID);
                        PrintSubjectsSetupNotCompleted(subjectsCount);
                        PrintAcceptedSubjectsSoFar(subjects, i);
                    }
                }
            }

            return subjects;
        }

        //
        static bool IsValid_SubjectName(string subName)
        {
            // التأكد أن الاسم غير فارغ
            if (string.IsNullOrWhiteSpace(subName))
                return false;

            // التأكد أن الاسم ليس حرف واحد فقط
            if (subName.Length < 2)
                return false;

            for (int i = 0; i < subName.Length; i++)
            {
                char ch = subName[i];

                if (!(char.IsLetter(ch) ||
                      ch == '-' ||
                      ch == '_' ||
                      ch == '#' ||
                      ch == '+'))
                {
                    return false;
                }
            }

            return true;
        }

        //
        static void PrintAcceptedSubjectsSoFar(string[] subjects, int soFar)
        {
            Console.WriteLine();

            for (int i = 0; i < soFar; i++)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"\t{i + 1}. ");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"{subjects[i]}");
            }

            Console.ResetColor();
        }

        //
        static void PrintSubjectsSetupNotCompleted(int subjectsCount)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t    Add subject Names");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");

            Console.WriteLine("\tYou can begin by adding the subject names.");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\tPlease note: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("this class includes ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write($"{subjectsCount}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" subjects.");

            Console.ResetColor();
        }

        //
        static void PrintSubjectsSetupCompleted(string[] subjects)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t     Subject Names");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\tThis step has been completed.");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\tSubject names ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("have already been added for this class.");

            PrintSubjectsNames(subjects);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n\t\t\t\t\t\t\t\t\t\t\tSubject setup completed...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

            Console.ReadKey();
            Console.ResetColor();
        }

        //
        static void SaveSubjectsTempData(string teacherID, string[] subjects)
        {
            string fileName = "TmpSub.txt";

            string[] dataToSave = new string[subjects.Length + 1];

            dataToSave[0] = teacherID;

            for (int i = 0; i < subjects.Length; i++)
            {
                dataToSave[i + 1] = subjects[i];
            }

            SetData(fileName, dataToSave);
        }

        // ============================================================================
        // F) دوال ادارة ادخال اسماء المواد
        // ============================================================================
        /*نهاية*/


































































        // ============================================================================
        // G) دوال ادارة ادخال اسماء الطلاب
        // ============================================================================
        /*بداية*/


        //
        static void AddStudentsNames(string teacherID)
        {
            //teacher: [0]=ID  [1]=Name  [2]=Class  [3]=SubjectsCount  [4]=StudentsCount
            string[] teacher = GetData(teacherID, "Teachers.txt");
            int studentsCount = int.Parse(teacher[4]);

            string[] studentsNames = GetStudentNamesData(teacherID);


            if (studentsNames != null)
            {
                PrintTeacherDetails(teacherID);
                PrintStudentsSetupCompleted(studentsNames);
            }
            else
            {
                PrintTeacherDetails(teacherID);
                PrintStudentsSetupNotCompleted(studentsCount);
                studentsNames = ReadValidatedStudentNames(studentsCount, teacherID);
                SaveStudentsTempData(teacherID, studentsNames);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n\n\t\t\t\t\t\t\t\t\t\t\tStudents setup completed...");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

                Console.ReadKey();
                Console.ResetColor();
            }

            RunMainMenuScreen(teacherID);
        }

        //
        static string[] GetStudentNamesData(string teacherID)
        {
            string[] savedData = GetData(teacherID, "Students.txt");
            if (savedData != null)
                return savedData;

            string[] tempData = GetData(teacherID, "TmpStu.txt");
            if (tempData != null)
                return tempData;


            return null;
        }

        //
        static void PrintStudentNames(string[] students)
        {
            Console.WriteLine();

            for (int i = 1; i < students.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"\t{i}. ");

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine(students[i]);
            }

            Console.ResetColor();
        }

        //
        static string[] ReadValidatedStudentNames(int studentsCount, string teacherID)
        {
            string[] students = new string[studentsCount];
            Console.WriteLine();

            for (int i = 0; i < studentsCount; i++)
            {
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write($"\t{i + 1}. ");

                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    string name = Console.ReadLine();

                    if (IsValid_Name(name))
                    {
                        students[i] = name;
                        break;
                    }
                    else
                    {
                        Console.Beep();

                        PrintTeacherDetails(teacherID);
                        PrintStudentsSetupNotCompleted(studentsCount);
                        PrintAcceptedStudentsSoFar(students, i);
                    }
                }
            }

            return students;
        }

        //
        static void PrintAcceptedStudentsSoFar(string[] students, int soFar)
        {
            Console.WriteLine();

            for (int i = 0; i < soFar; i++)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"\t{i + 1}. ");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"{students[i]}");
            }

            Console.ResetColor();
        }

        //
        static void PrintStudentsSetupNotCompleted(int StudentsCount)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t    Add Student Names");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");

            Console.WriteLine("\tYou can begin by adding the students names.");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\tPlease note: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Your class has ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write($"{StudentsCount}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" Students.");

            Console.ResetColor();
        }

        //
        static void PrintStudentsSetupCompleted(string[] students)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t     Student Names");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\tThis step has been completed.");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\tStudent names ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("have already been added for this class.");

            PrintStudentNames(students);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n\t\t\t\t\t\t\t\t\t\t\tStudents setup completed...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

            Console.ReadKey();
            Console.ResetColor();
        }

        //
        static void SaveStudentsTempData(string teacherID, string[] students)
        {
            string fileName = "TmpStu.txt";

            string[] dataToSave = new string[students.Length + 1];

            dataToSave[0] = teacherID;

            for (int i = 0; i < students.Length; i++)
            {
                dataToSave[i + 1] = students[i];
            }

            SetData(fileName, dataToSave);
        }

        // ============================================================================
        // G) دوال ادارة ادخال اسماء الطلاب
        // ============================================================================
        /*نهاية*/
























































        // ============================================================================
        // H) دوال ادارة ادخال علامات الطلاب
        // ============================================================================
        /*بداية*/


        //
        static void AddStudentsMarks(string teacherID)
        {
            string[] SubjectsNames = GetSubjectsNamesData(teacherID);
            string[] StudentsNames = GetStudentNamesData(teacherID);

            if (SubjectsNames == null)
            {
                PrintTeacherDetails(teacherID);
                PrintSubjectNotFoundMessage();
            }
            else if (StudentsNames == null)
            {
                PrintTeacherDetails(teacherID);
                PrintStudentNotFoundMessage();
            }
            else
            {
                string[,] studentMarksData = GetStudentsMarksData(teacherID);

                if (studentMarksData == null)
                {
                    ReadValidatedStudentsMarks(teacherID, StudentsNames, SubjectsNames);
                }
                else
                {
                    PrintMarksSetupCompleted(teacherID);
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n\n\t\t\t\t\t\t\t\t\t\t\tMarks setup completed...");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");
            }

            Console.ReadKey();
            RunMainMenuScreen(teacherID);
        }

        //
        static void PrintSubjectNotFoundMessage()
        {
            Console.WriteLine("\n\n\n\n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\tWarning!!!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\tNo subjects have been added for your class.");
            Console.WriteLine("\tPlease add subject names first.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\tOR ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Make sure the data has been saved...");

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\n\n\n\t\t\t\t\t\t\t\t\t\t\tOperation cancelled...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

            Console.ResetColor();
        }

        //
        static void PrintStudentNotFoundMessage()
        {
            Console.WriteLine("\n\n\n\n");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\tWarning!!!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\tNo student names found for your class.");
            Console.WriteLine("\tPlease add students names first.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\tOR ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Make sure the data has been saved...");

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\n\n\n\t\t\t\t\t\t\t\t\t\t\tOperation cancelled...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

            Console.ResetColor();
        }

        //
        static string[,] GetStudentsMarksData(string teacherID)
        {
            string[,] tempData = GetMarksData(teacherID, "TmpMrk.txt");
            if (tempData != null)
                return tempData;

            string[,] savedData = GetMarksData(teacherID, "StuMarks.txt");
            if (savedData != null)
                return savedData;

            return null;
        }

        //
        static string[,] ReadValidatedStudentsMarks(string teacherID, string[] studentsNames, string[] subjectsNames)
        {
            int studentsCountRow = studentsNames.Length - 1;      //[0]=teacherID غير محسوب
            int subjectsCountColumn = subjectsNames.Length - 1;   //[0]=teacherID غير محسوب
            int currentMark = 0;

            string[,] marks = new string[studentsCountRow, subjectsCountColumn + 1];

            for (int row = 0; row < studentsCountRow; row++)
            {
                string studentName = studentsNames[row + 1];
                marks[row, 0] = studentName;
                currentMark = 0;

                for (int column = 0; column < subjectsCountColumn; column++)
                {
                    currentMark++;
                    DisplayMarksEntryProgress(studentName, teacherID, studentsCountRow, subjectsCountColumn, row + 1, column + 1);
                    PrintAcceptedMarksSoFar(subjectsNames, marks, row, column);

                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write($"\t{currentMark}. {subjectsNames[column + 1]}: ");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    string mark = Console.ReadLine();

                    while (!IsValid_Mark(mark))
                    {
                        Console.Beep();

                        DisplayMarksEntryProgress(studentName, teacherID, studentsCountRow, subjectsCountColumn, row + 1, column + 1);
                        PrintAcceptedMarksSoFar(subjectsNames, marks, row, column);

                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write($"\t{currentMark}. {subjectsNames[column + 1]}: ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        mark = Console.ReadLine();
                    }

                    marks[row, column + 1] = mark;
                }
            }

            SaveStudentsMarksTempData(teacherID, marks);
            return marks;
        }

        //
        static void DisplayMarksEntryProgress(string name, string teacherID, int studentsCount, int subjectsCount, int currentStudent, int currentSubject)
        {
            int rightColumn = 26;
            PrintTeacherDetails(teacherID);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t    Add Student Mark");
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\tStudent: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{currentStudent} ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write($"Of {studentsCount}");


            Console.CursorLeft = rightColumn;


            Console.Write($"|   Subjects: ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"{currentSubject} ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"Of {subjectsCount}");


            Console.Write("\tName: ");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write($"{name}");


            Console.CursorLeft = rightColumn;


            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("|   Grade: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("0 ");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("to ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("100");

            Console.ResetColor();
        }

        //
        static bool IsValid_Mark(string mark)
        {
            // لا يمكن أن تكون فارغة
            if (mark == null)
                return false;

            if (mark.Length == 0)
                return false;

            // يجب أن تحتوي فقط على أرقام
            for (int i = 0; i < mark.Length; i++)
            {
                if (char.IsDigit(mark[i]) == false)
                    return false;
            }

            // تحويلها إلى رقم للتحقق من المجال
            int value = int.Parse(mark);

            // يجب أن تكون بين 0 و 100
            if (value < 0 || value > 100)
                return false;

            return true;
        }

        //
        static void PrintAcceptedMarksSoFar(string[] subjectsNames, string[,] marks, int row, int soFarColumn)
        {
            Console.WriteLine("\n\n");

            for (int column = 0; column < soFarColumn; column++)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"\t{column + 1}. {subjectsNames[column + 1]}: ");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"{marks[row, column + 1]}");
            }

            Console.ResetColor();
        }

        //
        static void PrintMarksSetupCompleted(string teacherID)
        {
            PrintTeacherDetails(teacherID);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t    Students Marks");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\tThis step has been completed.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\tMarks have already been entered for this class.");

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("\n\t* ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("You can:");
            Console.WriteLine("\t- Show All Marks");
            Console.WriteLine("\t- Update Marks");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\t  From the Main Menu.");

            Console.ResetColor();
        }

        //
        static void SaveStudentsMarksTempData(string teacherID, string[,] marks)
        {
            string fileName = "TmpMrk.txt";
            SetMarksData(teacherID, fileName, marks);
        }

        // ============================================================================
        // H) دوال ادارة ادخال علامات الطلاب
        // ============================================================================
        /*نهاية*/




































































        // ============================================================================
        // I) دوال ادارة حفظ البيانات في ملفات دائمة
        // ============================================================================
        /*بداية*/


        //
        static void SaveAll(string teacherID)
        {
            string[] tmpSubjects = GetData(teacherID, "TmpSub.txt");
            string[] tmpStudents = GetData(teacherID, "TmpStu.txt");
            string[,] tmpMarks = GetMarksData(teacherID, "TmpMrk.txt");

            bool goToSaveEffect = false;

            if (tmpSubjects != null)
            {
                goToSaveEffect = true;
                SetData("Subjects.txt", tmpSubjects);
                ClearTempFile("TmpSub.txt");
            }

            if (tmpStudents != null)
            {
                goToSaveEffect = true;
                SetData("Students.txt", tmpStudents);
                ClearTempFile("TmpStu.txt");
            }

            if (tmpMarks != null)
            {
                if (IsTempMarksDifferentFromSavedMarks(teacherID))
                    RemoveClassStudentsSavedMarks(teacherID, "StuMarks.txt");

                goToSaveEffect = true;
                SetMarksData(teacherID, "StuMarks.txt", tmpMarks);
                ClearTempFile("TmpMrk.txt");
            }

            if (goToSaveEffect)
            {
                GoToSaveEffect(teacherID);
            }
            else
            {
                PrintNothingToSaveMessage(teacherID);
            }

            Console.ReadKey();
            RunMainMenuScreen(teacherID);
        }

        //
        static void GoToSaveEffect(string teacherID)
        {
            PrintTeacherDetails(teacherID);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t        Save All");
            Console.WriteLine("\t------------------------\n\n");

            Console.Write("\tThis step will ");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("Save All ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("temporary data.");
            Console.WriteLine("\tThis may take a few seconds to process.");

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\n\n\n\tplease wait...");

            int totalColoredSpaces = 40;
            Random rnd = new Random();

            Console.Write("\t");

            for (int i = 0; i < totalColoredSpaces; i++)
            {
                Console.BackgroundColor = ConsoleColor.DarkGreen;
                Console.Write(" ");
                Thread.Sleep(rnd.Next(120, 200)); // سرعة عشوائية
            }

            Console.ResetColor();
            Console.WriteLine("");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n\t\t\t\t\t\t\t\t\t\t\tData saved successfully");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");

            Console.ResetColor();
        }

        //
        static void PrintNothingToSaveMessage(string teacherID)
        {
            PrintTeacherDetails(teacherID);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.WriteLine("\t        Save All");
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\tThere is no new data to save.");
            Console.WriteLine("\tNo new temporary data was found.");

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\n\n\t\t\t\t\t\t\t\t\t\t\tNothing to save");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Back");
        }

        //
        static bool IsTempMarksDifferentFromSavedMarks(string teacherID)
        {
            string[,] tmpMarks = GetMarksData(teacherID, "TmpMrk.txt");
            string[,] savedMarks = GetMarksData(teacherID, "StuMarks.txt");


            if (tmpMarks == null && savedMarks == null)
                return false;


            if (tmpMarks == null || savedMarks == null)
                return true;

            // مقارنة كل القيم داخل المصفوفتين
            for (int row = 0; row < tmpMarks.GetLength(0); row++)
            {
                for (int col = 0; col < tmpMarks.GetLength(1); col++)
                {
                    if (tmpMarks[row, col] != savedMarks[row, col])
                        return true;
                }
            }


            return false;
        }

        //
        //
        static void RemoveClassStudentsSavedMarks(string teacherID, string fileName)
        {
            string[] lines = File.ReadAllLines(fileName);

            using (StreamWriter writer = new StreamWriter(fileName, false))
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    if (lines[i].StartsWith(teacherID + "|") == false)
                    {
                        writer.WriteLine(lines[i]);
                    }
                }
            }
        }

        // ============================================================================
        // I) دوال ادارة حفظ البيانات في ملفات دائمة
        // ============================================================================
        /*نهاية*/



































































        // ============================================================================
        // Q) دوال ادارة تسجيل الخروج من الحساب
        // ============================================================================
        /*بداية*/

        //
        static void Quit(string teacherID)
        {
            if (HasUnsavedTempData(teacherID))
            {
                string unsavedDataItemsTxt = GetUnsavedTempDataItems(teacherID);
                PrintUnsavedDataWarning(teacherID, unsavedDataItemsTxt, ConsoleColor.White);

                string choice = GetLogoutChoice(teacherID, unsavedDataItemsTxt);
                GoTo_LogoutAction(choice, teacherID);
            }
            else
            {
                LogOutAffect();
                ClearAllTempFiles();
                RunWelcomeScreen();
            }
        }

        //
        static void PrintUnsavedDataWarning(string teacherID, string unsavedDataTxt, ConsoleColor color)
        {
            PrintTeacherDetails(teacherID);

            Console.ForegroundColor = color;
            Console.WriteLine("\n\n\n\n\t------------------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t         Log Out");
            Console.ForegroundColor = color;
            Console.WriteLine("\t------------------------\n\n");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\tWarning ⚠️");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\tYou have unsaved data in the temporary files.");
            Console.WriteLine("\tThe following data has not been saved yet:");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"{unsavedDataTxt}");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("\t\t\t\t\t\t\t\t\t\tLog Out Anyway .");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("1");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t\t\t\t\t\t\t\t\t\t<<< Go.ToMenu  .");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("2");

            Console.ResetColor();
        }

        //
        static string GetUnsavedTempDataItems(string teacherID)
        {
            string[] tmpSubjects = GetData(teacherID, "TmpSub.txt");
            string[] tmpStudents = GetData(teacherID, "TmpStu.txt");
            string[,] tmpMarks = GetMarksData(teacherID, "TmpMrk.txt");

            string unsavedDataItemsTxt = "";

            if (tmpSubjects != null)
                unsavedDataItemsTxt += "\n\t- Subjects Names 💾";

            if (tmpStudents != null)
                unsavedDataItemsTxt += "\n\t- Students Names 💾";

            if (tmpMarks != null)
                unsavedDataItemsTxt += "\n\t- Students Marks 💾";

            return unsavedDataItemsTxt;
        }

        //
        static bool HasUnsavedTempData(string teacherID)
        {
            string[] tmpSubjects = GetData(teacherID, "TmpSub.txt");
            string[] tmpStudents = GetData(teacherID, "TmpStu.txt");
            string[,] tmpMarks = GetMarksData(teacherID, "TmpMrk.txt");

            return
                tmpSubjects != null || tmpStudents != null || tmpMarks != null;
        }

        //
        static string GetLogoutChoice(string teacherID, string unsavedDataTxt)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            string choice = Console.ReadLine();
            Console.ResetColor();

            while (choice != "2" && choice != "3")
            {
                Console.Beep();
                PrintUnsavedDataWarning(teacherID, unsavedDataTxt, ConsoleColor.Red);
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                choice = Console.ReadLine();
                Console.ResetColor();
            }

            return choice;
        }

        //
        static void GoTo_LogoutAction(string choice, string teacherID)
        {
            switch (choice)
            {
                case "1":
                    LogOutAffect();
                    ClearAllTempFiles();
                    RunWelcomeScreen();
                    break;

                case "2":
                    RunMainMenuScreen(teacherID);
                    break;
            }
        }

        // ============================================================================
        // Q) دوال ادارة تسجيل الخروج من الحساب
        // ============================================================================
        /*نهاية*/
    }
}
