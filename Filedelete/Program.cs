using System;
using System.IO;

class Program
{
    static void Main()
    {
        string folderPath = @"D:\Sidharth";

        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine("Folder not found.");
            return;
        }

        string[] files = Directory.GetFiles(folderPath, "*.xls*");

        foreach (string file in files)
        {
            DateTime fileDate = File.GetLastWriteTime(file);

            if (fileDate.Date == DateTime.Now.Date)
            {
                try
                {
                    File.Delete(file);
                    Console.WriteLine("Deleted: " + Path.GetFileName(file));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        Console.WriteLine("Cleaning completed");
        Console.ReadLine();
    }
}