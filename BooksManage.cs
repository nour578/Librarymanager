using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace LibraryManager
{
    public static class BooksManage
    {
        public static void AddBook()
        {
            try
            {
                Console.Write("أدخل اسم الكتاب: ");
                string name = Console.ReadLine();
                Console.Write("أدخل اسم المؤلف: ");
                string author = Console.ReadLine();

                MyFiles.SaveBookToFile(name, author);
                Console.WriteLine("✅ تم إضافة الكتاب بنجاح.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ أثناء إضافة الكتاب: {ex.Message}");
            }
        }

        public static void ShowAllBooks()
        {
            try
            {
                string[] files = MyFiles.GetAllBookFiles();
                if (files.Length == 0)
                {
                    Console.WriteLine("📭 لا توجد كتب في المكتبة.");
                    return;
                }

                Console.WriteLine("📚 قائمة الكتب:");
                foreach (var file in files)
                {
                    var book = MyFiles.ReadBookFromFile(Path.GetFileNameWithoutExtension(file));
                    if (book != null)
                        Console.WriteLine($"- {book.Value.Item1} (المؤلف: {book.Value.Item2})");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ أثناء عرض الكتب: {ex.Message}");
            }
        }

        public static void SearchBook()
        {
            Console.Write("أدخل اسم الكتاب للبحث: ");
            string searchName = Console.ReadLine();

            var book = MyFiles.ReadBookFromFile(searchName);
            if (book != null)
                Console.WriteLine($"📖 اسم الكتاب: {book.Value.Item1} - المؤلف: {book.Value.Item2}");
            else
                Console.WriteLine("❌ الكتاب غير موجود.");
        }

        public static void DeleteBook()
        {
            Console.Write("أدخل اسم الكتاب لحذفه: ");
            string name = Console.ReadLine();

            if (MyFiles.DeleteBookFile(name))
                Console.WriteLine("🗑 تم حذف الكتاب بنجاح.");
            else
                Console.WriteLine("❌ الكتاب غير موجود.");
        }

        public static void UpdateBook()
        {
            Console.Write("أدخل اسم الكتاب الذي تريد تعديله: ");
            string name = Console.ReadLine();

            var book = MyFiles.ReadBookFromFile(name);
            if (book != null)
            {
                Console.WriteLine($"📖 الكتاب الحالي: {book.Value.Item1} - المؤلف: {book.Value.Item2}");
                Console.Write("أدخل اسم الكتاب الجديد: ");
                string newName = Console.ReadLine();
                Console.Write("أدخل اسم المؤلف الجديد: ");
                string newAuthor = Console.ReadLine();

                MyFiles.DeleteBookFile(name);
                MyFiles.SaveBookToFile(newName, newAuthor);
                Console.WriteLine("✅ تم تعديل بيانات الكتاب بنجاح.");
            }
            else
            {
                Console.WriteLine("❌ الكتاب غير موجود.");
            }
        }
    }
}