using System;
using System.Threading;

namespace MarksSys
{
    internal partial class Program
    {




        /// <summary>
        /// هذه الدالة تبدأ تنفيذ شاشة تسجيل الدخول حيث تطلب من المستخدم إدخال
        /// بيانات الدخول الخاصة به ثم تستخدم رقم الهوية الذي يتم إدخاله لتحديد
        /// ما إذا كان يمكن الانتقال إلى القائمة الرئيسية الخاصة به
        /// 
        /// تقوم الدالة باستدعاء دالة إدخال بيانات تسجيل الدخول للحصول على رقم
        /// هوية المستخدم ثم تمرر هذا الرقم إلى الدالة المسؤولة عن تحديد الخطوة
        /// التالية وهي إما فتح القائمة الرئيسية إذا كانت البيانات صحيحة أو
        /// متابعة إجراءات فشل تسجيل الدخول إذا كانت البيانات غير صحيحة
        /// 
        /// بهذه الطريقة تكون هذه الدالة نقطة البداية لمسار تسجيل الدخول وتربط
        /// بين إدخال بيانات المستخدم وبين الانتقال إلى واجهة العمل الرئيسية
        /// </summary>
        static void RunLoginScreen()
        {
            string userID = GetUserLoginID();
            GoTo_MainMenu_AfterLogin(userID);
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// هذه الدالة تعرض الجزء العلوي من شاشة تسجيل الدخول حيث تقوم بإظهار
        /// عنوان البرنامج ثم رسالة توضح للمستخدم أن اسم المعلم ورقم هويته هما
        /// بيانات الدخول المطلوبة للمتابعة داخل النظام
        /// 
        /// يتم استدعاء هذه الدالة في كل مرة يتم فيها طلب إدخال بيانات تسجيل الدخول
        /// حتى تبقى شاشة الإدخال واضحة ومنظمة للمستخدم أثناء إدخال الاسم ورقم الهوية
        /// أو عند إعادة المحاولة بعد إدخال بيانات غير صحيحة
        /// 
        /// بهذه الطريقة تضمن هذه الدالة أن واجهة تسجيل الدخول تظهر دائما بنفس الشكل
        /// قبل إدخال البيانات مما يجعل خطوات تسجيل الدخول واضحة ومتسلسلة داخل البرنامج
        /// </summary>
        static void PrintLoginHeader()
        {
            PrintAppTitle();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\tGood to see you again!");
            Console.Write("\tYour ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Name ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("and ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("ID ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("are your login key.");
            Console.WriteLine("\t-----------------------------\n");

            Console.WriteLine("");
            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// هذه الدالة تعرض حقول إدخال بيانات تسجيل الدخول للمستخدم مع تمييزها
        /// بلون يدل على أن الإدخال مطلوب بشكل طبيعي دون وجود خطأ سابق
        /// 
        /// تقوم الدالة بعرض مكان إدخال اسم المعلم ثم مكان إدخال رقم الهوية
        /// مع إبقاء الاسم الذي تم إدخاله ظاهرا على الشاشة أثناء الانتقال
        /// إلى خطوة إدخال رقم الهوية حتى يبقى المستخدم متابعا لما أدخله
        /// في الخطوة السابقة
        /// 
        /// يتم استخدام هذه الدالة عند عرض شاشة إدخال بيانات تسجيل الدخول
        /// في الحالة الأولى قبل حدوث أي خطأ أو عند إعادة عرض الشاشة بعد
        /// إدخال قيمة صحيحة بحيث تبقى واجهة الإدخال واضحة ومنظمة أثناء
        /// متابعة خطوات تسجيل الدخول داخل البرنامج
        /// </summary>
        static void PrintLoginQuestion_Yellow(string name)
        {
            // Name
            Console.Write("\t");
            PrintStarColor(ConsoleColor.Yellow);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Please provide your name: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(name);
            Console.WriteLine();


            // ID
            Console.Write("\t");
            PrintStarColor(ConsoleColor.Yellow);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Please provide your ID: ");
            Console.WriteLine();


            // Forgot ID
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\t Forgot ID (Soon)");

            Console.ResetColor();
        }

        /// <summary>
        /// هذه الدالة تعرض حقول إدخال بيانات تسجيل الدخول مع تمييزها بلون يدل
        /// على أن الإدخال السابق كان غير صحيح وأن المستخدم يحتاج إلى إعادة إدخال
        /// البيانات مرة أخرى بشكل صحيح
        /// 
        /// تقوم الدالة بعرض اسم المعلم الذي تم إدخاله سابقا ثم تعرض رقم الهوية
        /// الذي أدخله المستخدم أيضا حتى يتمكن من مراجعتهما قبل إعادة المحاولة
        /// دون الحاجة إلى إدخالهما من البداية دون معرفة سبب الخطأ
        /// 
        /// يتم استخدام هذه الدالة عند إعادة عرض شاشة تسجيل الدخول بعد فشل محاولة
        /// إدخال البيانات بحيث يظهر للمستخدم بوضوح أن هناك خطأ في الإدخال وأنه
        /// يجب تصحيح البيانات قبل متابعة تسجيل الدخول داخل البرنامج
        /// </summary>
        static void PrintLoginQuestion_Red(string name, string id)
        {
            // Name
            Console.Write("\t");
            PrintStarColor(ConsoleColor.Red);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Please provide your name: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(name);
            Console.WriteLine();


            // ID
            Console.Write("\t");
            PrintStarColor(ConsoleColor.Red);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Please provide your ID: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(id);
            Console.WriteLine();


            // Forgot ID
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\t Forgot ID (Soon)");

            Console.ResetColor();
        }

        /// <summary>
        /// هذه الدالة تعرض حقول إدخال بيانات تسجيل الدخول بعد التأكد من صحة
        /// اسم المعلم ورقم الهوية بحيث يظهر للمستخدم أن عملية الإدخال تمت
        /// بنجاح وأن البرنامج يستعد للانتقال إلى الخطوة التالية
        /// 
        /// تقوم الدالة بعرض اسم المعلم الذي تم إدخاله مع إظهار رقم الهوية
        /// بشكل مخفي للحفاظ على وضوح شكل الواجهة أثناء الانتقال إلى داخل
        /// البرنامج دون إعادة عرض الرقم بالكامل على الشاشة
        /// 
        /// يتم استخدام هذه الدالة مباشرة بعد نجاح التحقق من بيانات تسجيل الدخول
        /// حتى تظهر شاشة الإدخال بحالة النجاح قبل الانتقال إلى القائمة الرئيسية
        /// الخاصة بالمعلم داخل البرنامج
        /// </summary>
        static void PrintLoginQuestion_Green(string name, string id)
        {
            // Name
            Console.Write("\t");
            PrintStarColor(ConsoleColor.Green);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Please provide your name: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(name);
            Console.WriteLine();


            // ID
            Console.Write("\t");
            PrintStarColor(ConsoleColor.Green);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Please provide your ID: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("*********");
            Console.WriteLine();


            // Forgot ID
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\t Forgot ID (Soon)");

            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// هذه الدالة تدير عملية إدخال بيانات تسجيل الدخول بالكامل حيث تطلب من
        /// المستخدم إدخال اسمه ثم رقم هويته وتتحقق من صحة هذه البيانات قبل السماح
        /// بالانتقال إلى داخل البرنامج
        /// 
        /// تقوم الدالة بعرض شاشة إدخال الاسم أولا ثم شاشة إدخال رقم الهوية وبعد ذلك
        /// تتحقق من صحة البيانات المدخلة فإذا كانت صحيحة تعيد رقم الهوية لاستخدامه
        /// لاحقا في تحميل بيانات الصف الخاصة بالمعلم داخل البرنامج
        /// 
        /// في حال كانت البيانات غير صحيحة تعيد عرض شاشة الإدخال مرة أخرى مع توضيح
        /// وجود خطأ وتسمح للمستخدم بإعادة المحاولة لعدد محدد من المرات قبل اعتبار
        /// محاولة تسجيل الدخول غير ناجحة
        /// 
        /// بهذه الطريقة تصبح هذه الدالة مسؤولة عن تنظيم خطوات إدخال بيانات تسجيل
        /// الدخول والتحقق منها ثم تمرير رقم هوية المعلم الصحيح إلى بقية أجزاء
        /// البرنامج لبدء العمل على بيانات الصف المرتبطة به
        /// </summary>
        static string GetUserLoginID()
        {
            int attempts = 0;

            while (attempts < 3)
            {
                string name = "";
                string id = "";

                // شاشة أولى: اسم
                PrintLoginHeader();
                if (attempts == 0) PrintLoginQuestion_Yellow(name);
                else PrintLoginQuestion_Red(name, id);
                PrintLoginAttempts(attempts);

                Console.Write("\tEnter your Name: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                name = Console.ReadLine();
                Console.ResetColor();

                // شاشة ثانية: رقم هوية
                PrintLoginHeader();
                if (attempts == 0) PrintLoginQuestion_Yellow(name);
                else PrintLoginQuestion_Red(name, id);
                PrintLoginAttempts(attempts);

                Console.Write("\tEnter your ID: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                id = Console.ReadLine();
                Console.ResetColor();

                // تحقق
                if (IsValidLogin(name, id))
                {
                    LoginSuccess(name, id);
                    return id;
                }

                Console.Beep();
                attempts++;
            }

            return null;
        }

        /// <summary>
        /// هذه الدالة تعرض حالة نجاح تسجيل الدخول بعد التأكد من صحة اسم المعلم
        /// ورقم هويته حيث تعيد عرض بيانات الدخول بشكل واضح ثم تعرض رسالة قصيرة
        /// توضح أن البرنامج بدأ الآن الدخول إلى داخل النظام
        /// 
        /// تقوم الدالة باستخدام الاسم ورقم الهوية اللذين تم إدخالهما لإظهار أن
        /// عملية التحقق تمت بنجاح ثم تعرض رسالة انتقالية قصيرة قبل فتح القائمة
        /// الرئيسية الخاصة بالمعلم داخل البرنامج
        /// 
        /// الهدف من هذه الدالة هو إعطاء المستخدم تأكيدا واضحا أن بيانات الدخول
        /// صحيحة وأن البرنامج انتقل فعليا من مرحلة تسجيل الدخول إلى مرحلة العمل
        /// على بيانات الصف المرتبطة به
        /// </summary>
        static void LoginSuccess(string name, string id)
        {
            PrintLoginHeader();
            PrintLoginQuestion_Green(name, id);
            Console.WriteLine("\n\n\n\n\n");
            Moment("Logging in");
        }





















        /// <summary>
        /// هذه الدالة تعرض عدد المحاولات المتبقية لتسجيل الدخول بعد كل إدخال
        /// غير صحيح لاسم المعلم أو رقم الهوية بحيث يعرف المستخدم كم محاولة
        /// ما زالت متاحة له قبل إيقاف عملية تسجيل الدخول
        /// 
        /// تقوم الدالة بعرض مؤشر بصري على الشاشة يوضح حالة المحاولات الثلاث
        /// المسموح بها حيث يتغير شكل العرض بعد كل محاولة فاشلة ليظهر للمستخدم
        /// أنه اقترب من الحد الأقصى للمحاولات المسموحة داخل البرنامج
        /// 
        /// يتم استخدام هذه الدالة أثناء تنفيذ خطوات تسجيل الدخول في كل مرة
        /// يتم فيها إعادة طلب إدخال البيانات بعد حدوث خطأ حتى تبقى حالة
        /// المحاولات واضحة للمستخدم أثناء متابعة عملية تسجيل الدخول
        /// </summary>
        static void PrintLoginAttempts(int attempts)
        {
            Console.WriteLine("\n\n\n\n");

            if (attempts == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\t*");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("**");
            }
            else if (attempts == 2)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\t**");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("*");
            }
            else if (attempts == 3)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\t***");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\t***");
            }

            Console.ResetColor();
        }




















        /// <summary>
        /// هذه الدالة تتحقق من أن اسم المعلم ورقم هويته المدخلين يطابقان بيانات
        /// معلم محفوظة مسبقا داخل ملف المعلمين قبل السماح بالدخول إلى داخل البرنامج
        /// 
        /// تقوم الدالة باستخدام رقم الهوية للبحث عن بيانات المعلم داخل ملف المعلمين
        /// ثم تقارن الاسم المدخل مع الاسم المرتبط بنفس رقم الهوية فإذا تطابقت القيمتان
        /// يتم اعتبار تسجيل الدخول صحيحا ويسمح للبرنامج بمتابعة الانتقال إلى القائمة
        /// الرئيسية الخاصة بهذا المعلم
        /// 
        /// بهذه الطريقة تضمن هذه الدالة أن الدخول إلى البرنامج يتم فقط باستخدام
        /// بيانات معلم موجودة فعليا داخل النظام وأن كل معلم يصل إلى بيانات الصف
        /// المرتبطة برقم هويته الصحيح داخل البرنامج
        /// </summary>
        static bool IsValidLogin(string userName, string id)
        {
            string[] teacher = GetData(id, "Teachers.txt");

            if (teacher == null)
                return false;

            if (teacher.Length < 2)
                return false;

            if (teacher[1] == userName)
                return true;

            return false;
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// هذه الدالة تعرض شاشة فشل تسجيل الدخول بعد استنفاد محاولات الإدخال
        /// وتطلب من المستخدم اختيار الخطوة التالية إما العودة إلى الشاشة الرئيسية
        /// أو الخروج من البرنامج
        /// 
        /// تقوم الدالة بعرض شاشة الفشل ثم تنتظر إدخال المستخدم وتستمر في طلب الإدخال
        /// حتى يتم اختيار أحد الخيارين الصحيحين فقط لضمان انتقال واضح إلى الخطوة التالية
        /// داخل البرنامج
        /// 
        /// بعد إدخال اختيار صحيح تعيد الدالة عرض الشاشة مع تمييز الخيار المحدد
        /// ثم تنتظر لحظة قصيرة قبل تنفيذ الانتقال الفعلي إلى الشاشة التالية حسب
        /// اختيار المستخدم سواء العودة إلى البداية أو إنهاء البرنامج
        /// 
        /// بهذه الطريقة تصبح هذه الدالة مسؤولة عن إدارة مرحلة ما بعد فشل تسجيل الدخول
        /// وتنظيم قرار المستخدم قبل مغادرة شاشة الفشل داخل النظام
        /// </summary>
        static void PrintLoginFailedMessage()
        {
            string choice = "";

            while (choice != "1" && choice != "2")
            {
                PrintLoginFailedScreen();
                Console.ForegroundColor = ConsoleColor.Yellow;
                choice = Console.ReadLine();
            }

            PrintLoginFailedScreen(choice);

            Console.ResetColor();
            Thread.Sleep(1650);
            Console.ResetColor();
            GoTo_ExitORHome_AfterSelectedOption(choice);
        }

        /// <summary>
        /// هذه الدالة تعرض شاشة فشل تسجيل الدخول بعد استنفاد عدد المحاولات المسموح بها
        /// حيث تقوم بعرض رسالة واضحة للمستخدم تفيد بعدم إمكانية التحقق من بيانات الدخول
        /// ثم تعرض خيارين للمتابعة وهما الخروج من البرنامج أو العودة إلى الشاشة الرئيسية
        /// 
        /// تبدأ الدالة بإعادة عرض عنوان البرنامج ثم تصدر تنبيها صوتيا لتنبيه المستخدم
        /// بأن عملية تسجيل الدخول توقفت ثم تعرض رسالة توضح سبب الإيقاف مع إظهار
        /// عنوان الدعم الفني كمرجع عند الحاجة
        /// 
        /// بعد ذلك تعرض الدالة في أسفل الشاشة خيار الخروج وخيار العودة إلى الشاشة
        /// الرئيسية ليتمكن المستخدم من اختيار الخطوة التالية بعد انتهاء محاولات
        /// تسجيل الدخول داخل البرنامج
        /// </summary>
        static void PrintLoginFailedScreen()
        {
            PrintAppTitle();
            Console.Beep();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\tToo many failed login attempts.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t-----------------------------\n\n");

            Console.WriteLine("\tAccess could not be verified!");
            Console.WriteLine("\tPlease try again shortly...");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\tsupport@marksflow.com");


            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\n\n\n\n\n\n\t\t\t\t\t\t\t\t\t\t\t<<< Go.Exit .");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Home .");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("2\n\n\n");
        }

        /// <summary>
        /// هذه الدالة تعرض شاشة فشل تسجيل الدخول بعد أن يقوم المستخدم باختيار
        /// الخطوة التالية حيث تعيد عرض نفس الشاشة مرة أخرى مع تمييز الخيار الذي
        /// تم اختياره قبل تنفيذ الانتقال الفعلي إلى الشاشة التالية
        /// 
        /// تستقبل الدالة رقم الخيار الذي أدخله المستخدم ثم تستخدمه لتحديد أي من
        /// الخيارين سيتم إظهاره بلون مميز سواء خيار الخروج من البرنامج أو خيار
        /// العودة إلى الشاشة الرئيسية حتى يكون القرار الذي تم اختياره واضحا على
        /// الشاشة قبل متابعة التنفيذ
        /// 
        /// يتم استدعاء هذه الدالة مباشرة بعد إدخال اختيار صحيح في شاشة فشل تسجيل
        /// الدخول وذلك لإظهار حالة الاختيار للمستخدم بشكل مرئي قبل الانتقال إلى
        /// الخطوة التالية داخل البرنامج        /// </summary>
        static void PrintLoginFailedScreen(string choice)
        {
            PrintAppTitle();
            Console.Beep();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\tToo many failed login attempts.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t-----------------------------\n\n");

            Console.WriteLine("\tAccess could not be verified!");
            Console.WriteLine("\tPlease try again shortly...");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\tsupport@marksflow.com");


            if (choice == "1")
                Console.ForegroundColor = ConsoleColor.Green;

            else
                Console.ForegroundColor = ConsoleColor.DarkGray;
            
            Console.Write("\n\n\n\n\n\n\t\t\t\t\t\t\t\t\t\t\t<<< Go.Exit .");
            Console.WriteLine("1");


            if (choice == "2")
                Console.ForegroundColor = ConsoleColor.Green;

            else
                Console.ForegroundColor = ConsoleColor.DarkGray;
            
            Console.Write("\t\t\t\t\t\t\t\t\t\t\t<<< Go.Home .");
            Console.WriteLine("2\n\n\n");
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// هذه الدالة تحدد الخطوة التالية بعد انتهاء محاولة تسجيل الدخول اعتمادا
        /// على نتيجة إدخال رقم هوية المعلم
        /// 
        /// تستقبل الدالة رقم هوية المعلم الناتج عن عملية تسجيل الدخول فإذا كان
        /// الرقم موجودا يتم الانتقال مباشرة إلى القائمة الرئيسية الخاصة بهذا
        /// المعلم لبدء العمل على بيانات الصف المرتبطة به داخل البرنامج
        /// 
        /// أما إذا لم يتم الحصول على رقم هوية صالح فهذا يعني أن تسجيل الدخول
        /// لم ينجح بعد استنفاد المحاولات المسموح بها لذلك يتم عرض شاشة فشل
        /// تسجيل الدخول والتي تسمح للمستخدم باختيار العودة إلى الشاشة الرئيسية
        /// أو الخروج من البرنامج
        /// </summary>
        static void GoTo_MainMenu_AfterLogin(string teacherID)
        {
            if (teacherID == null)
            {
                PrintLoginFailedMessage();
                Thread.Sleep(1500);
            }
            else
                RunMainMenuScreen(teacherID);
        }

        /// <summary>
        /// هذه الدالة تنفذ الانتقال إلى الشاشة التالية بعد اختيار المستخدم في
        /// شاشة فشل تسجيل الدخول حيث تحدد ما إذا كان المستخدم يريد الخروج من
        /// البرنامج أو العودة إلى شاشة البداية
        /// 
        /// تستقبل الدالة رقم الخيار الذي أدخله المستخدم ثم تستخدمه لتحديد جهة
        /// الانتقال فإذا تم اختيار الخيار الأول يتم فتح شاشة الخروج أما إذا تم
        /// اختيار الخيار الثاني يتم الرجوع إلى شاشة البداية لإعادة محاولة الدخول
        /// إلى النظام من جديد
        /// 
        /// بهذه الطريقة تجمع هذه الدالة مسار الانتقال بعد شاشة فشل تسجيل الدخول
        /// في مكان واحد واضح داخل البرنامج بدلا من توزيع أوامر الانتقال داخل
        /// أكثر من جزء من الكود
        /// </summary>
        static void GoTo_ExitORHome_AfterSelectedOption(string choice)
        {
            if (choice == "1")
            {
                RunExitScreen();
            }
            else if (choice == "2")
            {
                RunWelcomeScreen();
            }
        }
    }
}
