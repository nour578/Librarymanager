using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace LibraryManager
{
    public static class MyFiles
    {
        public static string BooksFolder = "books";

        public static void CreateBooksFolder()
        {
            if (!Directory.Exists(BooksFolder))
                Directory.CreateDirectory(BooksFolder);
        }

        public static void SaveBookToFile(string fileName, string author)
        {
            string filePath = Path.Combine(BooksFolder, fileName + ".dat");
            using (BinaryWriter writer = new BinaryWriter(File.Open(filePath, FileMode.Create)))
            {
                writer.Write(fileName);
                writer.Write(author);
            }
        }

        public static (string, string)? ReadBookFromFile(string fileName)
        {
            string filePath = Path.Combine(BooksFolder, fileName + ".dat");
            if (!File.Exists(filePath)) return null;

            using (BinaryReader reader = new BinaryReader(File.Open(filePath, FileMode.Open)))
            {
                string name = reader.ReadString();
                string author = reader.ReadString();
                return (name, author);
            }
        }

        public static string[] GetAllBookFiles()
        {
            return Directory.GetFiles(BooksFolder, "*.dat");
        }

        public static bool DeleteBookFile(string fileName)
        {
            string filePath = Path.Combine(BooksFolder, fileName + ".dat");
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }
    }
}