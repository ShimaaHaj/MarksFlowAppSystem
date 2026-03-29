using System;
using System.Threading;

namespace MarksSys
{
    internal partial class Program
    {




        /// <summary>
        /// هذه الدالة تبدأ تنفيذ خطوات إنشاء حساب معلم جديد داخل النظام حيث
        /// تستقبل اسم المعلم أولا ثم تنتقل معه إلى مرحلة إدخال بيانات الصف
        /// المرتبطة به مثل رقم الهوية واسم الصف وعدد المواد وعدد الطلاب
        /// 
        /// بعد إدخال هذه البيانات تقوم الدالة بحفظها داخل ملف المعلمين ليصبح
        /// هذا المعلم معروفا داخل النظام ويمكن استخدام رقم هويته لاحقا للدخول
        /// إلى البرنامج والعمل على بيانات الصف المرتبطة به
        /// 
        /// بعد التأكد من حفظ بيانات المعلم بنجاح تقوم الدالة بالانتقال مباشرة
        /// إلى القائمة الرئيسية الخاصة به لبدء العمل داخل البرنامج لأول مرة
        /// </summary>
        static void RunSignUpScreen()
        {
            string userName = GetUserName();

            //teacherFileData: [0]=ID  [1]=Name  [2]=Class  [3]=SubjectsCount  [4]=StudentsCount
            string[] teacherFileData = GetTeachingProfileAnswers(userName);
            GoTo_MainMenu_AfterSignUp(teacherFileData[0]);
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//























        /*_________________________________________________________________________________________________________________________________________________________________________________________________________________*/

        // دوال لواجهة استقبال اسم المستخدم //
        /*_________________________________________________________________________________________________________________________________________________________________________________________________________________*/
        /*بداية*/


        /// <summary>
        /// هذه الدالة تعرض شاشة طلب إدخال اسم المعلم أثناء إنشاء الحساب الجديد
        /// حيث تقوم بعرض رسالة الترحيب الخاصة بمرحلة التسجيل ثم تعرض سطر إدخال
        /// الاسم مع تحديد لون المؤشر حسب حالة الإدخال الحالية
        /// 
        /// تستقبل الدالة حالتين تحددان شكل العرض حيث تستخدم الحالة الأولى عند
        /// إدخال اسم غير صحيح ليظهر سطر الإدخال بلون يدل على وجود خطأ بينما تستخدم
        /// الحالة الثانية عند إدخال اسم صحيح ليتم عرض الاسم الذي أدخله المستخدم
        /// بلون يؤكد نجاح الإدخال قبل الانتقال إلى الخطوة التالية
        /// 
        /// يتم استدعاء هذه الدالة في كل مرة يتم فيها طلب إدخال الاسم سواء عند
        /// الإدخال لأول مرة أو عند إعادة المحاولة بعد إدخال قيمة غير صحيحة أو
        /// عند تأكيد الاسم الصحيح قبل متابعة إنشاء ملف المعلم داخل النظام
        /// </summary>
        static void PrintRequestUserName(bool invalid, bool success, string userName)
        {
            PrintAppTitle();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\tLet's Create Your Account.");
            Console.Write("\tMay I Know Your ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Name");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("?");

            Console.WriteLine("\t-----------------------------\n\n\n");

            if (success == true)
                Console.ForegroundColor = ConsoleColor.Green;
            else if (invalid == true)
                Console.ForegroundColor = ConsoleColor.Red;
            else
                Console.ForegroundColor = ConsoleColor.Yellow;

            Console.Write("\t*");

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("My name is: ");

            if (success == true)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(userName);
            }

            Console.ResetColor();
        }


        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// هذه الدالة تدير عملية إدخال اسم المعلم أثناء إنشاء الحساب حيث تطلب
        /// من المستخدم إدخال اسمه ثم تتحقق من صحة الاسم قبل السماح بالانتقال
        /// إلى مرحلة إدخال بيانات الصف المرتبطة به
        /// 
        /// تقوم الدالة بعرض شاشة إدخال الاسم ثم قراءة القيمة التي يدخلها المستخدم
        /// وبعد ذلك ترسل الاسم إلى دالة التحقق من صحة الاسم للتأكد من أنه يحتوي
        /// على أحرف فقط وبطول مناسب قبل اعتماده داخل النظام
        /// 
        /// في حال كان الاسم غير صالح تعيد الدالة عرض شاشة الإدخال مرة أخرى مع
        /// تمييز سطر الإدخال بلون يدل على وجود خطأ وتستمر في طلب الاسم حتى يتم
        /// إدخال قيمة صحيحة يمكن استخدامها لاحقا عند إنشاء ملف المعلم داخل البرنامج
        /// 
        /// بعد إدخال اسم صحيح تعيد الدالة عرض الاسم بلون يؤكد نجاح الإدخال ثم
        /// تعيد الاسم إلى الدالة التي استدعتها ليتم استخدامه في متابعة خطوات
        /// إنشاء الحساب داخل النظام
        /// </summary>
        static string GetUserName()
        {
            string userName = "";
            bool invalid = false;

            while (true)
            {
                PrintRequestUserName(invalid, false, "");

                Console.ForegroundColor = ConsoleColor.Yellow;
                userName = Console.ReadLine();
                Console.ResetColor();

                if (IsValid_Name(userName))
                {
                    PrintRequestUserName(false, true, userName);
                    Thread.Sleep(1500);
                    return userName;
                }

                Console.Beep();
                invalid = true;
            }
        }


        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//

























        /// <summary>
        /// هذه الدالة تتحقق من أن اسم المعلم المدخل صالح للاستخدام أثناء إنشاء الحساب
        /// قبل اعتماده ضمن بيانات المعلم داخل النظام
        /// 
        /// تقوم الدالة بفحص الاسم للتأكد من أنه غير فارغ وأن طوله مناسب وأنه يحتوي
        /// على أحرف فقط دون أرقام أو رموز حتى يتم استخدامه لاحقا بشكل صحيح داخل
        /// واجهات البرنامج وداخل ملف المعلمين
        /// 
        /// يتم استدعاء هذه الدالة مباشرة بعد إدخال الاسم من المستخدم لتحديد ما إذا
        /// كان يمكن الانتقال إلى مرحلة إدخال بيانات الصف أو يجب إعادة طلب الاسم
        /// مرة أخرى قبل متابعة إنشاء الحساب
        /// </summary>
        static bool IsValid_Name(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            if (name.Length < 3)
                return false;

            if (NameHasOnlyLetters(name) == false)
                return false;

            return true;
        }

        /// <summary>
        /// هذه الدالة تتحقق من أن اسم المعلم يحتوي على أحرف فقط دون وجود أرقام
        /// أو رموز وذلك لضمان أن الاسم المدخل يمكن استخدامه لاحقا بشكل مناسب
        /// داخل واجهات البرنامج وداخل ملف المعلمين
        /// 
        /// تقوم الدالة بفحص كل حرف من حروف الاسم بالتتابع وإذا وجدت أي رمز لا
        /// يمثل حرفا تعتبر الاسم غير صالح وتعيد نتيجة تدل على ضرورة إعادة إدخال الاسم
        /// مرة أخرى قبل متابعة إنشاء الحساب داخل النظام
        /// 
        /// يتم استدعاء هذه الدالة من داخل دالة التحقق من صحة الاسم كجزء من شروط
        /// اعتماد الاسم قبل الانتقال إلى مرحلة إدخال بيانات الصف الخاصة بالمعلم
        /// </summary>
        static bool NameHasOnlyLetters(string name)
        {
            for (int i = 0; i < name.Length; i++)
            {
                if (!char.IsLetter(name[i]))
                    return false;
            }

            return true;
        }


        /*_________________________________________________________________________________________________________________________________________________________________________________________________________________*/

        // دوال لواجهة استقبال اسم المستخدم //
        /*_________________________________________________________________________________________________________________________________________________________________________________________________________________*/
        /*نهاية*/







































































        /*_________________________________________________________________________________________________________________________________________________________________________________________________________________*/

        // دوال لواجهة استقبال بيانات رقم هوية المعلم, اسم الصف, عدد المواضيع والطلاب //
        /*_________________________________________________________________________________________________________________________________________________________________________________________________________________*/
        /*بداية*/


        /// <summary>
        /// هذه الدالة تعرض بداية مرحلة إدخال بيانات ملف المعلم بعد اعتماد اسمه
        /// حيث تقوم بإظهار اسم المعلم الذي تم إدخاله ثم تعرض رسالة توضح أن
        /// الخطوة التالية هي استكمال بيانات الصف المرتبطة به داخل النظام
        /// 
        /// تساعد هذه الدالة المستخدم على معرفة أنه انتقل فعليا من مرحلة إدخال
        /// الاسم إلى مرحلة إدخال بيانات الملف التعليمي مثل رقم الهوية واسم الصف
        /// وعدد المواد وعدد الطلاب قبل حفظ هذه البيانات داخل ملف المعلمين
        /// 
        /// يتم استدعاء هذه الدالة قبل عرض كل سؤال من أسئلة إعداد ملف المعلم حتى
        /// يبقى اسم المعلم ظاهرا في أعلى الشاشة أثناء إدخال بقية البيانات المرتبطة به
        /// خلال خطوات إنشاء الحساب داخل البرنامج
        /// </summary>
        static void PrintSigningUpAs(string userName)
        {
            PrintAppTitle();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\tLet's Create Your Account.");
            Console.Write("\tSigning Up As: ");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(userName);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\t-----------------------------\n\n\n");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\tNice to meet you, Mr.{userName}!");
            Console.Write("\tLet's complete your ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("teaching profile");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(".\n");
            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//
























        /// <summary>
        /// هذه الدالة تدير مرحلة إدخال بيانات الملف التعليمي للمعلم بعد اعتماد اسمه
        /// حيث تقود المستخدم خطوة بخطوة لإدخال رقم الهوية واسم الصف وعدد المواد
        /// وعدد الطلاب ثم تجمع هذه البيانات معا لاستخدامها داخل النظام
        /// 
        /// تقوم الدالة باستدعاء دوال الأسئلة بالترتيب بحيث يتم إدخال كل قيمة بعد
        /// التأكد من صحة القيمة السابقة مع إبقاء البيانات المدخلة ظاهرة على الشاشة
        /// أثناء الانتقال بين الأسئلة حتى تبقى خطوات إنشاء الحساب واضحة للمستخدم
        /// 
        /// بعد إدخال جميع البيانات تقوم الدالة بعرض رسالة تؤكد اكتمال إعداد ملف
        /// المعلم ثم تحفظ هذه البيانات داخل ملف المعلمين ليصبح هذا المعلم جاهزا
        /// للعمل داخل النظام باستخدام رقم هويته المرتبط ببيانات الصف الخاصة به
        /// 
        /// في النهاية تعيد الدالة جميع البيانات المدخلة إلى الدالة التي استدعتها
        /// حتى يتم استخدامها للانتقال إلى القائمة الرئيسية الخاصة بالمعلم
        /// </summary>
        static string[] GetTeachingProfileAnswers(string userName)
        {
            string id = AskQ1_ID(userName);
            string className = AskQ2_Class(userName, id);
            string subjectsNum = AskQ3_Subjects(userName, id, className);
            string studentsNum = AskQ4_Students(userName, id, className, subjectsNum);

            string[] answers = { id, className, subjectsNum, studentsNum };

            PrintProfileCompletedMessage();
            SaveTeacherProfile(userName, answers);

            return answers;
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//



























        /// <summary>
        /// هذه الدالة تدير خطوة إدخال رقم هوية المعلم أثناء إعداد ملفه داخل النظام
        /// حيث تعرض سؤال رقم الهوية ثم تستقبل القيمة المدخلة وتتحقق من صحتها
        /// قبل اعتمادها والانتقال إلى السؤال التالي
        /// 
        /// تقوم الدالة أولا بعرض شاشة إعداد الملف ثم تعرض سؤال رقم الهوية وتقرأ
        /// القيمة التي يدخلها المستخدم وبعد ذلك تعيد طلب الإدخال ما دام الرقم
        /// غير صالح حتى يتم إدخال رقم صحيح يمكن اعتماده داخل ملف المعلم
        /// 
        /// بعد إدخال رقم صحيح تعيد الدالة عرض نفس السؤال بحالة تؤكد نجاح الإدخال
        /// مع إبقاء رقم الهوية ظاهرا على الشاشة ثم تعيد هذه القيمة لتستخدم لاحقا
        /// في بقية خطوات إنشاء الحساب وربط بيانات الصف بهذا المعلم
        /// </summary>
        static string AskQ1_ID(string userName)
        {
            string id = "";

            PrintSigningUpAs(userName);
            PrintQ1_Yellow();

            Console.ForegroundColor = ConsoleColor.Yellow;
            id = Console.ReadLine();
            Console.ResetColor();

            while (CheckTeacherAnswer(0, id) == false)
            {
                Console.Beep();

                PrintSigningUpAs(userName);
                PrintQ1_Red();

                Console.ForegroundColor = ConsoleColor.Yellow;
                id = Console.ReadLine();
                Console.ResetColor();
            }

            PrintSigningUpAs(userName);
            Q1(id);

            return id;
        }

        /// <summary>
        /// هذه الدالة تعرض سؤال إدخال رقم هوية المعلم في حالته الطبيعية أثناء
        /// إعداد ملف المعلم حيث يظهر السؤال بلون يدل على أن الإدخال مطلوب الآن
        /// ولم تحدث فيه مشكلة بعد
        /// 
        /// تقوم الدالة بعرض رقم السؤال ثم علامة الإدخال ثم نص السؤال نفسه حتى
        /// تكون شاشة إدخال رقم الهوية واضحة للمستخدم عند هذه الخطوة من إنشاء الحساب
        /// 
        /// يتم استدعاء هذه الدالة عند عرض السؤال لأول مرة قبل التحقق من القيمة
        /// المدخلة وذلك لتهيئة المستخدم لإدخال رقم الهوية المطلوب داخل النظام
        /// </summary>
        static void PrintQ1_Yellow()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t1. ");
            PrintStarColor(ConsoleColor.Yellow);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter your ID number (9-Digit): ");
            Console.ResetColor();
        }

        /// <summary>
        /// هذه الدالة تعرض سؤال إدخال رقم هوية المعلم بعد إدخال قيمة غير صحيحة
        /// حيث يظهر السؤال بنفس الشكل السابق لكن مع تمييز علامة الإدخال بلون
        /// يدل على وجود خطأ وأن المستخدم يحتاج إعادة إدخال الرقم مرة أخرى
        /// 
        /// تقوم الدالة بإعادة عرض رقم السؤال ثم علامة الإدخال بلون الخطأ ثم نص
        /// السؤال نفسه حتى تبقى خطوة إدخال رقم الهوية واضحة أثناء إعادة المحاولة
        /// 
        /// يتم استدعاء هذه الدالة مباشرة بعد فشل التحقق من رقم الهوية لإعادة عرض
        /// السؤال بحالة الخطأ قبل قراءة القيمة الجديدة من المستخدم
        /// </summary>
        static void PrintQ1_Red()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t1. ");
            PrintStarColor(ConsoleColor.Red);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter your ID number (9-Digit): ");
            Console.ResetColor();
        }

        /// <summary>
        /// هذه الدالة تعرض سؤال رقم هوية المعلم بعد إدخال قيمة صحيحة حيث يتم
        /// إعادة عرض السؤال نفسه مع إظهار رقم الهوية الذي أدخله المستخدم بلون
        /// يدل على نجاح هذه الخطوة واعتمادها ضمن بيانات ملف المعلم
        /// 
        /// تقوم الدالة بإظهار رقم السؤال ثم علامة الإدخال بلون النجاح ثم تعرض
        /// نص السؤال متبوعا برقم الهوية الذي تم إدخاله حتى يبقى هذا الرقم ظاهرا
        /// على الشاشة أثناء الانتقال إلى السؤال التالي من خطوات إنشاء الحساب
        /// 
        /// يتم استدعاء هذه الدالة مباشرة بعد نجاح التحقق من رقم الهوية لتأكيد
        /// اعتماد القيمة قبل متابعة إدخال بقية بيانات الصف المرتبطة بالمعلم
        /// </summary>
        static void Q1(string idNumber)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t1. ");
            PrintStarColor(ConsoleColor.Green);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter your ID number (9-Digit): ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(idNumber);
            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//



























        /// <summary>
        /// هذه الدالة تدير خطوة إدخال اسم الصف أثناء إعداد ملف المعلم بعد اعتماد
        /// رقم الهوية حيث تعرض السؤال الخاص باسم الصف ثم تستقبل القيمة المدخلة
        /// وتتحقق من صحتها قبل اعتمادها والانتقال إلى السؤال التالي
        /// 
        /// تقوم الدالة أولا بعرض شاشة إعداد الملف مع إبقاء رقم الهوية الذي تم إدخاله
        /// سابقا ظاهرا على الشاشة ثم تعرض سؤال اسم الصف وتقرأ القيمة التي يدخلها
        /// المستخدم وتستمر في طلب الإدخال ما دام اسم الصف غير صالح حتى يتم إدخال
        /// قيمة صحيحة يمكن اعتمادها ضمن بيانات الصف المرتبطة بهذا المعلم
        /// 
        /// بعد إدخال اسم صف صحيح تعيد الدالة عرض السؤال بحالة تؤكد نجاح الإدخال
        /// مع إبقاء اسم الصف ظاهرا على الشاشة ثم تعيد هذه القيمة لاستخدامها في
        /// متابعة إدخال بقية بيانات الصف داخل خطوات إنشاء الحساب
        /// </summary>
        static string AskQ2_Class(string userName, string id)
        {
            string cls = "";

            PrintSigningUpAs(userName);
            Q1(id);
            PrintQ2_Yellow();

            Console.ForegroundColor = ConsoleColor.Yellow;
            cls = Console.ReadLine();
            Console.ResetColor();

            while (CheckTeacherAnswer(1, cls) == false)
            {
                Console.Beep();

                PrintSigningUpAs(userName);
                Q1(id);
                PrintQ2_Red();

                Console.ForegroundColor = ConsoleColor.Yellow;
                cls = Console.ReadLine();
                Console.ResetColor();
            }

            PrintSigningUpAs(userName);
            Q1(id);
            Q2(cls);

            return cls;
        }

        /// <summary>
        /// هذه الدالة تعرض سؤال إدخال اسم الصف في حالته الطبيعية أثناء إعداد
        /// ملف المعلم حيث يظهر السؤال بلون يدل على أن هذه الخطوة هي الخطوة
        /// الحالية المطلوب من المستخدم إدخالها
        /// 
        /// تقوم الدالة بعرض رقم السؤال ثم علامة الإدخال ثم نص السؤال نفسه حتى
        /// تكون خطوة إدخال اسم الصف واضحة للمستخدم بعد الانتهاء من إدخال رقم الهوية
        /// 
        /// يتم استدعاء هذه الدالة عند عرض سؤال اسم الصف لأول مرة قبل التحقق من
        /// القيمة المدخلة وذلك لتهيئة المستخدم لإدخال اسم الصف المطلوب داخل النظام
        /// </summary>
        static void PrintQ2_Yellow()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t2. ");
            PrintStarColor(ConsoleColor.Yellow);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter your class name: ");
            Console.ResetColor();
        }

        /// <summary>
        /// هذه الدالة تعرض سؤال إدخال اسم الصف بعد إدخال قيمة غير صحيحة حيث
        /// يتم إعادة عرض السؤال مع تمييز علامة الإدخال بلون يدل على أن القيمة
        /// السابقة غير مقبولة وأنه يجب إدخال اسم صف صحيح قبل متابعة إنشاء الحساب
        /// 
        /// تقوم الدالة بإظهار رقم السؤال ثم علامة الإدخال بحالة الخطأ ثم نص السؤال
        /// نفسه حتى تبقى خطوة إدخال اسم الصف واضحة أثناء إعادة المحاولة دون فقدان
        /// تسلسل خطوات إعداد ملف المعلم داخل البرنامج
        /// 
        /// يتم استدعاء هذه الدالة مباشرة بعد فشل التحقق من اسم الصف لإعادة عرض
        /// السؤال بحالة الخطأ قبل قراءة القيمة الجديدة من المستخدم
        /// </summary>
        static void PrintQ2_Red()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t2. ");
            PrintStarColor(ConsoleColor.Red);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter your class name: ");
            Console.ResetColor();
        }

        /// <summary>
        /// هذه الدالة تعرض سؤال اسم الصف بعد إدخال قيمة صحيحة حيث تعيد عرض
        /// السؤال نفسه مع إظهار اسم الصف الذي تم اعتماده بلون يدل على نجاح
        /// هذه الخطوة أثناء إعداد ملف المعلم
        /// 
        /// تقوم الدالة بعرض رقم السؤال ثم علامة الإدخال بلون النجاح ثم تعرض
        /// نص السؤال متبوعا باسم الصف الذي أدخله المستخدم حتى يبقى ظاهرا
        /// على الشاشة أثناء الانتقال إلى السؤال التالي
        /// 
        /// يتم استدعاء هذه الدالة مباشرة بعد نجاح التحقق من اسم الصف لتثبيت
        /// هذه القيمة ضمن تسلسل بيانات ملف المعلم قبل متابعة بقية الأسئلة
        /// </summary>
        static void Q2(string className)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t2. ");
            PrintStarColor(ConsoleColor.Green);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter your class name: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(className);
            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//


























        /// <summary>
        /// 
        /// </summary>
        static string AskQ3_Subjects(string userName, string id, string cls)
        {
            string subjects = "";

            PrintSigningUpAs(userName);
            Q1(id);
            Q2(cls);
            PrintQ3_Yellow();

            Console.ForegroundColor = ConsoleColor.Yellow;
            subjects = Console.ReadLine();
            Console.ResetColor();

            while (CheckTeacherAnswer(2, subjects) == false)
            {
                Console.Beep();

                PrintSigningUpAs(userName);
                Q1(id);
                Q2(cls);
                PrintQ3_Red();

                Console.ForegroundColor = ConsoleColor.Yellow;
                subjects = Console.ReadLine();
                Console.ResetColor();
            }

            PrintSigningUpAs(userName);
            Q1(id);
            Q2(cls);
            Q3(subjects);

            return subjects;
        }

        /// <summary>
        /// 
        /// </summary>
        static void PrintQ3_Yellow()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t3. ");
            PrintStarColor(ConsoleColor.Yellow);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter how many subjects this class has (1-13): ");
            Console.ResetColor();
        }

        /// <summary>
        /// 
        /// </summary>
        static void PrintQ3_Red()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t3. ");
            PrintStarColor(ConsoleColor.Red);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter how many subjects this class has (1-13): ");
            Console.ResetColor();
        }

        /// <summary>
        /// 
        /// </summary>
        static void Q3(string subjects)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t3. ");
            PrintStarColor(ConsoleColor.Green);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter how many subjects this class has (1-13): ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(subjects);
            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//


























        /// <summary>
        /// 
        /// </summary>
        static string AskQ4_Students(string userName, string id, string cls, string subjects)
        {
            string students = "";

            PrintSigningUpAs(userName);
            Q1(id);
            Q2(cls);
            Q3(subjects);
            PrintQ4_Yellow();

            Console.ForegroundColor = ConsoleColor.Yellow;
            students = Console.ReadLine();
            Console.ResetColor();

            while (CheckTeacherAnswer(3, students) == false)
            {
                Console.Beep();

                PrintSigningUpAs(userName);
                Q1(id);
                Q2(cls);
                Q3(subjects);
                PrintQ4_Red();

                Console.ForegroundColor = ConsoleColor.Yellow;
                students = Console.ReadLine();
                Console.ResetColor();
            }

            PrintSigningUpAs(userName);
            Q1(id);
            Q2(cls);
            Q3(subjects);
            Q4(students);

            return students;
        }

        /// <summary>
        /// 
        /// </summary>
        static void PrintQ4_Yellow()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t4. ");
            PrintStarColor(ConsoleColor.Yellow);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter number of students in this class (1-40): ");
            Console.ResetColor();
        }

        /// <summary>
        /// 
        /// </summary>
        static void PrintQ4_Red()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t4. ");
            PrintStarColor(ConsoleColor.Red);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter number of students in this class (1-40): ");
            Console.ResetColor();
        }

        /// <summary>
        /// 
        /// </summary>
        static void Q4(string students)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("\t4. ");
            PrintStarColor(ConsoleColor.Green);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter number of students in this class (1-40): ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(students);
            Console.ResetColor();
        }

























        /// <summary>
        /// 
        /// </summary>
        static void PrintStarColor(ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write("*");
            Console.ResetColor();
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//


























        /// <summary>
        /// هذه الدالة تحدد نوع التحقق المطلوب لكل إجابة أثناء إعداد ملف المعلم
        /// حيث تستقبل رقم السؤال والقيمة التي أدخلها المستخدم ثم توجه هذه القيمة
        /// إلى دالة التحقق المناسبة لها حسب نوع البيانات المطلوبة في تلك الخطوة
        /// 
        /// فحين يكون السؤال خاصا برقم الهوية يتم فحصه بقواعد رقم الهوية وحين يكون
        /// خاصا باسم الصف أو عدد المواد أو عدد الطلاب يتم فحصه بالقواعد الخاصة
        /// بكل نوع منها حتى يبقى التحقق من الإجابات منظما ومرتبطا بترتيب الأسئلة
        /// داخل خطوات إنشاء الحساب
        /// 
        /// بهذه الطريقة تجمع هذه الدالة قرار التحقق في مكان واحد واضح مما يسهل
        /// قراءة الكود وتطويره لاحقا عند الحاجة إلى تعديل شروط أحد الأسئلة
        /// </summary>
        static bool CheckTeacherAnswer(int index, string input)
        {
            if (index == 0) return IsValid_ID(input);
            else if (index == 1) return IsValid_ClassName(input);
            else if (index == 2) return IsValid_SubjectsCount(input);
            else if (index == 3) return IsValid_StudentsCount(input);

            return false;
        }

        /// <summary>
        /// هذه الدالة تتحقق من أن رقم هوية المعلم المدخل موجود مسبقا داخل
        /// ملف المعلمين حتى لا يتم إنشاء حساب جديد برقم مستخدم من قبل
        /// 
        /// تقوم الدالة بالبحث عن رقم الهوية داخل ملف المعلمين ثم تعيد نتيجة
        /// توضح هل هذا الرقم مرتبط بالفعل بمعلم محفوظ داخل النظام أم لا
        /// 
        /// يتم استخدام هذه الدالة أثناء إنشاء الحساب للتأكد من أن رقم الهوية
        /// الجديد فريد ويمكن اعتماده قبل حفظ بيانات المعلم داخل الملف
        /// </summary>
        static bool IsTeacherIdExists(string id)
        {
            return GetData(id, "Teachers.txt") != null;
        }

        /// <summary>
        /// هذه الدالة تتحقق من أن رقم هوية المعلم المدخل موجود مسبقا داخل
        /// ملف المعلمين حتى لا يتم إنشاء حساب جديد برقم مستخدم من قبل
        /// 
        /// تقوم الدالة بالبحث عن رقم الهوية داخل ملف المعلمين ثم تعيد نتيجة
        /// توضح هل هذا الرقم مرتبط بالفعل بمعلم محفوظ داخل النظام أم لا
        /// 
        /// يتم استخدام هذه الدالة أثناء إنشاء الحساب للتأكد من أن رقم الهوية
        /// الجديد فريد ويمكن اعتماده قبل حفظ بيانات المعلم داخل الملف
        /// </summary>
        static bool IsValid_ID(string id)
        {
            if (IsTeacherIdExists(id)) return false;
            if (string.IsNullOrWhiteSpace(id)) return false;
            if (id.Length != 9) return false;

            for (int i = 0; i < id.Length; i++)
                if (char.IsDigit(id[i]) == false)
                    return false;

            return true;
        }

        /// <summary>
        /// هذه الدالة تتحقق من أن اسم الصف المدخل صالح للاستخدام داخل ملف
        /// المعلم قبل اعتماده ضمن بيانات الصف المرتبطة به
        /// 
        /// تقوم الدالة بفحص اسم الصف للتأكد من أنه غير فارغ وأن طوله مناسب
        /// حتى يمكن استخدامه لاحقا بشكل واضح عند عرض بيانات الصف في الواجهة
        /// الرئيسية وفي بقية أجزاء البرنامج
        /// 
        /// يتم استدعاء هذه الدالة مباشرة بعد إدخال اسم الصف لتحديد ما إذا
        /// كان يمكن اعتماد هذه القيمة والانتقال إلى السؤال التالي أو يجب
        /// إعادة طلب اسم الصف مرة أخرى
        /// </summary>
        static bool IsValid_ClassName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (name.Length < 3) return false;
            return true;
        }

        /// <summary>
        /// هذه الدالة تتحقق من أن عدد المواد المدخل صالح للاستخدام ضمن بيانات
        /// الصف قبل اعتماده داخل ملف المعلم
        /// 
        /// تقوم الدالة أولا بالتأكد من أن القيمة المدخلة يمكن فهمها كعدد صحيح
        /// ثم تتحقق من أن هذا العدد يقع ضمن المجال المسموح به في البرنامج
        /// حتى يتمكن النظام لاحقا من بناء عدد المواد بالشكل الصحيح داخل ملفات
        /// الصف والعلامات
        /// 
        /// يتم استدعاء هذه الدالة مباشرة بعد إدخال عدد المواد لتحديد ما إذا
        /// كان يمكن اعتماد هذه القيمة والانتقال إلى السؤال التالي أو يجب
        /// إعادة طلبها مرة أخرى
        /// </summary>
        static bool IsValid_SubjectsCount(string txt)
        {
            if (int.TryParse(txt, out int n) == false) return false;
            if (n < 1 || n > 13) return false;
            return true;
        }

        /// <summary>
        /// هذه الدالة تتحقق من أن عدد الطلاب المدخل صالح للاستخدام ضمن بيانات
        /// الصف قبل اعتماده داخل ملف المعلم
        /// 
        /// تقوم الدالة أولا بالتأكد من أن القيمة المدخلة تمثل عددا صحيحا ثم
        /// تتحقق من أن هذا العدد يقع ضمن المجال الذي يسمح به البرنامج حتى
        /// يتمكن النظام لاحقا من تجهيز بيانات الطلاب والعلامات بعدد صحيح
        /// ومناسب للصف
        /// 
        /// يتم استدعاء هذه الدالة مباشرة بعد إدخال عدد الطلاب لتحديد ما إذا
        /// كان يمكن اعتماد هذه القيمة وإنهاء مرحلة إدخال بيانات الصف أو يجب
        /// إعادة طلبها مرة أخرى 
        /// </summary>
        static bool IsValid_StudentsCount(string txt)
        {
            if (int.TryParse(txt, out int n) == false) return false;
            if (n < 1 || n > 40) return false;
            return true;
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//



























        /// <summary>
        /// 
        /// </summary>
        static void PrintProfileCompletedMessage()
        {
            Console.WriteLine("\n\n\n");
            Console.ForegroundColor = ConsoleColor.Green;
            TypeWriterEffect("\tYour teaching profile is completed successfully!", 83);
            Console.ForegroundColor = ConsoleColor.White;

            Moment("Just a moment");
            Console.ResetColor();
            Thread.Sleep(1500);
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//


























        /// <summary>
        /// هذه الدالة تعرض رسالة انتظار قصيرة على الشاشة مع مؤشر حركة بسيط
        /// يتحرك بجانب النص لإظهار أن البرنامج يقوم الآن بتنفيذ خطوة انتقالية
        /// قبل المتابعة إلى المرحلة التالية
        /// 
        /// تستقبل الدالة نصا يتم عرضه قبل مؤشر الحركة ثم تقوم بتحريك مجموعة
        /// من الرموز بالتتابع في نفس مكان المؤشر لإعطاء إحساس بأن البرنامج
        /// ما زال يعمل ولم يتوقف أثناء الانتقال بين الشاشات أو بعد تنفيذ عملية
        /// مهمة مثل حفظ بيانات المعلم
        /// 
        /// يتم استخدام هذه الدالة بعد الرسائل الانتقالية مثل رسالة اكتمال إنشاء
        /// ملف المعلم لإظهار لحظة انتظار قصيرة قبل متابعة تنفيذ الخطوة التالية
        /// داخل البرنامج
        /// </summary>
        static void Moment(string txt)
        {
            if (txt == "")
            Console.Write($"{txt}  ");
            else
            Console.Write($"\t{txt}  ");

            string spinner = "|/-\\|/-\\|/-\\|/-\\|/-\\|/-\\|/-\\|/-\\|/-\\ ";

            for (int i = 0; i < spinner.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write(spinner[i]);
                Thread.Sleep(120);
                Console.Write("\b");
            }
        }

        //__________________________________________________________________________________________________//
        //__________________________________________________________________________________________________//


























        /// <summary>
        /// هذه الدالة تحدد الخطوة التالية بعد إنهاء إنشاء حساب المعلم وحفظ بياناته
        /// حيث تتحقق أولا من أن بياناته أصبحت موجودة فعلا داخل ملف المعلمين ثم
        /// تنقل البرنامج إلى القائمة الرئيسية الخاصة به إذا تم الحفظ بنجاح
        /// 
        /// تقوم الدالة باستخدام رقم هوية المعلم للبحث عن بياناته داخل ملف المعلمين
        /// فإذا تم العثور عليها فهذا يعني أن إنشاء الحساب اكتمل بشكل صحيح وأن
        /// المعلم أصبح جاهزا للدخول إلى النظام والعمل على بيانات صفه
        /// 
        /// أما إذا لم يتم العثور على البيانات فلا يتم الانتقال إلى القائمة الرئيسية
        /// بل يعود البرنامج إلى شاشة البداية لأن ملف المعلم لم يصبح جاهزا بعد
        /// للمتابعة داخل النظام
        /// </summary>
        static void GoTo_MainMenu_AfterSignUp(string teacherID)
        {
            //teacher: [0]=ID  [1]=Name  [2]=Class  [3]=SubjectsCount  [4]=StudentsCount
            string[] teacher = GetData(teacherID, "Teachers.txt");

            if (teacher != null)
                RunMainMenuScreen(teacherID);
            else
                RunWelcomeScreen();
        }

























        /// <summary>
        /// هذه الدالة تحدد الخطوة التالية بعد إنهاء إنشاء حساب المعلم وحفظ بياناته
        /// حيث تتحقق أولا من أن بياناته أصبحت موجودة فعلا داخل ملف المعلمين ثم
        /// تنقل البرنامج إلى القائمة الرئيسية الخاصة به إذا تم الحفظ بنجاح
        /// 
        /// تقوم الدالة باستخدام رقم هوية المعلم للبحث عن بياناته داخل ملف المعلمين
        /// فإذا تم العثور عليها فهذا يعني أن إنشاء الحساب اكتمل بشكل صحيح وأن
        /// المعلم أصبح جاهزا للدخول إلى النظام والعمل على بيانات صفه
        /// 
        /// أما إذا لم يتم العثور على البيانات فلا يتم الانتقال إلى القائمة الرئيسية
        /// بل يعود البرنامج إلى شاشة البداية لأن ملف المعلم لم يصبح جاهزا بعد
        /// للمتابعة داخل النظام
        /// </summary>
        static void SaveTeacherProfile(string userName, string[] answers)
        {
            string[] teacherData =
            {
                answers[0],   // Teacher ID
                userName,     // Teacher Name (كان متغير لوحده)
                answers[1],   // Class Name
                answers[2],   // Subjects Count
                answers[3]    // Students Count
            };

            SetData("Teachers.txt", teacherData);
        }
    }
}
