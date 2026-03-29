using System;
using System.Threading;

namespace MarksSys
{
    internal partial class Program
    {




        /// <summary>
        /// هذه الدالة تعرض شاشة البداية الأولى عند تشغيل البرنامج حيث تقوم بتهيئة
        /// واجهة الترحيب للمستخدم من خلال عرض عنوان البرنامج ثم رسالة الترحيب ثم
        /// خيارات الدخول مثل تسجيل الدخول أو إنشاء حساب جديد أو الخروج من البرنامج
        /// 
        /// بعد عرض هذه العناصر تنتظر الدالة اختيار المستخدم ثم تنقله مباشرة إلى
        /// الشاشة المناسبة حسب اختياره سواء إلى شاشة تسجيل الدخول أو إنشاء الحساب
        /// أو شاشة الخروج وبذلك تمثل هذه الدالة نقطة البداية الفعلية للتنقل داخل البرنامج
        /// بعد تشغيله مباشرة
        /// </summary>
        static void RunWelcomeScreen()
        {
            PrintAppTitle();
            PrintWelcomeText(0, 1500);
            PrintAccessOptions(false, "");

            string choice = GetUserAccessOption();
            GoTo_ExitORSignupORLogin_AfterSelectedOption(choice);
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary.1>
        /// هذه الدالة مسؤولة عن عرض عنوان المشروع في جميع الواجهات داخل البرنامج.
        /// عند استدعاء هذه الدالة يتم مسح محتوى الواجهة السابقة وعرض عنوان 
        /// المشروع للواجهة الجديدة، وذلك بهدف الحفاظ على نظافة الكود وتنظيمه.
        /// 
        /// اعتماد هذا الأسلوب يجعل عملية الصيانة والتطوير أكثر سهولة،
        /// فأي تعديل مستقبلي على شكل العنوان أو لونه أو طريقة عرضه
        /// يتم في هذا المكان فقط دون الحاجة للبحث في بقية أجزاء البرنامج.
        /// 
        /// عند الانتقال إلى أي واجهة جديدة يتم استدعاء هذه الدالة،
        /// بحيث يبدأ العرض من شاشة نظيفة ويكون عنوان المشروع ظاهرًا
        /// بشكل ثابت في جميع الواجهات داخل النظام.
        /// 
        /// بعد عرض العنوان يتم إعادة إعدادات اللون إلى وضعها الطبيعي
        /// حتى لا تتأثر بقية عناصر الواجهة.
        /// </summary>
        static void PrintAppTitle()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n\t\t\t\t\t\tMarks Flow App System\n\n\n\n");

            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// هذه الدالة تعرض رسالة الترحيب بالمستخدم عند بداية تشغيل البرنامج حيث
        /// تقدم له تعريفا بسيطا عن البرنامج وتوضح أنه مخصص لإدارة الطلاب والمواد
        /// والعلامات بطريقة سهلة قبل الانتقال إلى خيارات الدخول
        /// 
        /// تقوم الدالة بعرض النص بشكل متدرج ليظهر للمستخدم كرسالة ترحيب تفاعلية
        /// في شاشة البداية مما يعطي إحساسا واضحا بأن البرنامج بدأ العمل وأنه
        /// ينتقل الآن إلى مرحلة اختيار طريقة الدخول إلى النظام
        /// 
        /// بهذه الطريقة تشكل هذه الرسالة الجزء التمهيدي الذي يسبق عرض خيارات
        /// تسجيل الدخول أو إنشاء الحساب في شاشة البداية
        /// </summary>
        static void PrintWelcomeText(int TypingSpeed, int SleepTime)
        {
            Thread.Sleep(SleepTime);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\tHi! Welcome to our program,\n");
            Thread.Sleep(SleepTime);

            Console.Write("\t");
            TypeWriterEffect("My name is ", TypingSpeed);

            Console.ForegroundColor = ConsoleColor.Magenta;
            TypeWriterEffect("shimaa", TypingSpeed);

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(",");

            Console.WriteLine();
            TypeWriterEffect("\tand I’m the developer of this application. ", TypingSpeed);

            Console.WriteLine();
            TypeWriterEffect("\tThis tool helps you manage students, ", TypingSpeed);

            Console.WriteLine();
            TypeWriterEffect("\tsubjects, and grades in a easy and simple way.  ", TypingSpeed);

            Console.ResetColor();
            Console.WriteLine("\n\n\n\n\n\n");
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// هذه الدالة تعرض النص على الشاشة حرفا بعد حرف بدلا من ظهوره مباشرة مرة واحدة
        /// حيث تستقبل النص المطلوب عرضه ثم تمر على كل حرف فيه وتكتبه على الشاشة بالتتابع
        /// مع توقف زمني بسيط بين كل حرف حسب السرعة التي يتم تمريرها لها
        /// 
        /// الهدف من استخدامها هنا هو إعطاء الواجهة أسلوب عرض جمالي يوحي بأن النص يتم
        /// كتابته أثناء تشغيل البرنامج وليس مجرد عرضه دفعة واحدة مما يجعل شاشة البداية
        /// أكثر حيوية ووضوحا للمستخدم
        /// 
        /// قيمة السرعة التي تستقبلها الدالة تحدد مدة التوقف بين كل حرف والذي يسمح للمبرمج
        /// بالتحكم بشكل ظهور النص حسب المكان الذي يتم استدعاؤها فيه داخل البرنامج
        /// </summary>
        static void TypeWriterEffect(string text, int TypingSpeed)
        {
            for (int i = 0; i < text.Length; i++)
            {
                Console.Write(text[i]);
                Thread.Sleep(TypingSpeed);
            }
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// هذه الدالة تعرض خيارات الدخول للمستخدم في شاشة البداية مثل تسجيل الدخول
        /// أو إنشاء حساب جديد أو الخروج من البرنامج مع تحديد شكل العرض حسب حالة الإدخال
        /// الحالية للمستخدم
        /// 
        /// تستقبل الدالة قيمتين تحددان طريقة عرض الخيارات حيث تستخدم القيمة الأولى
        /// لمعرفة ما إذا كان المستخدم أدخل اختيارا غير صحيح فتقوم بإظهار رسالة تنبيه
        /// مناسبة بينما تستخدم القيمة الثانية لمعرفة الخيار الذي تم اختياره بالفعل
        /// حتى يتم تمييزه أثناء عرضه على الشاشة
        /// 
        /// تقوم الدالة بعد ذلك بطباعة عنوان خيارات الدخول ثم تعرض جميع الخيارات الثلاثة
        /// مع تمرير كل خيار إلى دالة مساعدة مسؤولة عن تلوين الخيار المختار وإظهار حالته
        /// بشكل واضح للمستخدم أثناء التنقل بين الخيارات
        /// 
        /// بهذه الطريقة تصبح هذه الدالة مسؤولة عن تنظيم عرض خيارات الدخول في شاشة البداية
        /// والتحكم في شكل ظهورها حسب حالة اختيار المستخدم قبل الانتقال إلى الشاشة التالية
        /// </summary>
        static void PrintAccessOptions(bool invalid, string selected)
        {
            if (invalid)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\tInvalid ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Access Option:");
            }
            else if (selected == "1")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\tWelcome back!");
            }
            else if (selected == "2")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\tGlad to have you!");
            }
            else if (selected == "3")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\tGoodbye!");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\tAccess Options:");
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t-----------------------------\n");
            Console.ResetColor();

            PrintOptionColorLine("1", "Login", selected);
            PrintOptionColorLine("2", "SignUp", selected);
            PrintOptionColorLine("3", "Exit", selected);

            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//






















        /// <summary>
        /// هذه الدالة تعرض خيارا واحدا من خيارات الدخول في شاشة البداية مع تحديد
        /// لونه حسب ما إذا كان هو الخيار المحدد حاليا أم لا
        /// 
        /// تستقبل الدالة رقم الخيار واسمه إضافة إلى رقم الخيار الذي اختاره المستخدم
        /// ثم تقارن بينهما لتحديد ما إذا كان هذا الخيار هو الخيار النشط الذي يجب
        /// تمييزه بلون مختلف أثناء عرض القائمة
        /// 
        /// الهدف من هذه الدالة هو فصل مسؤولية تلوين الخيارات عن الدالة الرئيسية
        /// التي تعرض القائمة بحيث يتم التحكم بشكل ظهور كل خيار من مكان واحد فقط
        /// مما يجعل تعديل شكل عرض الخيارات لاحقا أسهل وأكثر تنظيما
        /// </summary>
        static void PrintOptionColorLine(string number, string text, string selected)
        {
            bool validSelected = (selected == "1" || selected == "2" || selected == "3");

            if (!validSelected)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"\t{number}");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($". {text}");
            }
            else if (selected == number)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\t{number}. {text}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"\t{number}. {text}");
            }

            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//






















        /// <summary>
        /// هذه الدالة تستقبل اختيار المستخدم من شاشة البداية وتتحقق من صحته قبل
        /// السماح بالانتقال إلى الخطوة التالية داخل البرنامج
        /// 
        /// تقوم الدالة بقراءة القيمة التي يدخلها المستخدم ثم تفحص هل هي أحد الخيارات
        /// المتاحة وهي تسجيل الدخول أو إنشاء حساب جديد أو الخروج من البرنامج
        /// فإذا كان الإدخال غير صحيح تعيد عرض شاشة البداية مرة أخرى مع إظهار تنبيه
        /// يوضح وجود خطأ وتطلب من المستخدم إعادة إدخال الاختيار
        /// 
        /// عند إدخال اختيار صحيح تقوم الدالة بإعادة عرض الخيارات مع تمييز الخيار
        /// المحدد ثم تنتظر لحظة قصيرة قبل إعادة هذا الاختيار إلى الدالة التي استدعتها
        /// حتى يتم الانتقال إلى الشاشة المناسبة حسب اختيار المستخدم
        /// </summary>
        static string GetUserAccessOption()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            string choice = Console.ReadLine();

            while (choice != "1" && choice != "2" && choice != "3")
            {
                Console.Beep();
                PrintAppTitle();
                PrintWelcomeText(0, 0);
                PrintAccessOptions(true, choice);

                Console.ForegroundColor = ConsoleColor.Yellow;
                choice = Console.ReadLine();
            }

            PrintAppTitle();
            PrintWelcomeText(0, 0);
            PrintAccessOptions(false, choice);
            Console.ResetColor();

            Thread.Sleep(1500);
            return choice;
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//






















        /// <summary>
        /// هذه الدالة تنقل تنفيذ البرنامج إلى الشاشة المناسبة حسب اختيار المستخدم
        /// بعد تحديده أحد خيارات شاشة البداية
        /// 
        /// تستقبل الدالة رقم الخيار الذي أدخله المستخدم ثم تحدد بناء عليه إلى أي
        /// شاشة يجب الانتقال حيث يتم فتح شاشة تسجيل الدخول عند اختيار الخيار الأول
        /// أو شاشة إنشاء حساب جديد عند اختيار الخيار الثاني أو شاشة الخروج عند
        /// اختيار الخيار الثالث
        /// 
        /// وجود هذه الدالة يجعل عملية الانتقال بين الشاشات بعد شاشة البداية واضحة
        /// ومركزة في مكان واحد داخل البرنامج بدلا من توزيع أوامر الانتقال داخل أكثر
        /// من جزء مما يسهل متابعة مسار التنفيذ عند قراءة الكود أو تطويره لاحقا
        /// </summary>
        static void GoTo_ExitORSignupORLogin_AfterSelectedOption(string choice)
        {
            if (choice == "1")
            {
                RunLoginScreen();
            }
            else if (choice == "2")
            {
                RunSignUpScreen();
            }
            else if (choice == "3")
            {
                RunExitScreen();
            }
        }
    }
}
