using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace LibraryManager
{
    class Program
    {
        public static MyFilesManager MyFiles { get; private set; }

        static void Main(string[] args)
        {
            try
            {
                // إنشاء كائن لإدارة الملفات
                MyFiles = new MyFilesManager();
                MyFiles.CreateBooksFolder();

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("===== نظام إدارة المكتبة =====");
                    Console.WriteLine("1. إضافة كتاب");
                    Console.WriteLine("2. عرض كل الكتب");
                    Console.WriteLine("3. البحث عن طريق الاسم");
                    Console.WriteLine("4. حذف كتاب");
                    Console.WriteLine("5. تعديل بيانات كتاب");
                    Console.WriteLine("6. خروج");
                    Console.Write("اختر رقم من القائمة: ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            BooksManage.AddBook();
                            break;
                        case "2":
                            BooksManage.ShowAllBooks();
                            break;
                        case "3":
                            BooksManage.SearchBook();
                            break;
                        case "4":
                            BooksManage.DeleteBook();
                            break;
                        case "5":
                            BooksManage.UpdateBook();
                            break;
                        case "6":
                            Console.WriteLine("تم الخروج من البرنامج.");
                            return;
                        default:
                            Console.WriteLine("❌ خيار غير صحيح، حاول مرة أخرى.");
                            break;
                    }

                    Console.WriteLine("\nاضغط أي مفتاح للعودة للقائمة...");
                    Console.ReadKey();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"حدث خطأ: {ex.Message}");
            }
        }
    }

    // مثال على كلاس إدارة الملفات
    class MyFilesManager
    {
        public void CreateBooksFolder()
        {
            string path = "Books";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                Console.WriteLine("📁 تم إنشاء مجلد الكتب بنجاح.");
            }
        }
    }
}



