using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Week3_IT_Elective
{
    internal static class AppDataStore
    {
        private static string ApplicationFolder
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Week3_IT-Elective");
            }
        }

        internal static void SaveLastCourse(string course)
        {
            Directory.CreateDirectory(ApplicationFolder);
            File.WriteAllText(Path.Combine(ApplicationFolder, "last-course.txt"), course ?? string.Empty, Encoding.UTF8);
        }

        internal static string ReadLastCourse()
        {
            string path = Path.Combine(ApplicationFolder, "last-course.txt");
            return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : null;
        }

        internal static void AppendLog(string level, string message)
        {
            Directory.CreateDirectory(ApplicationFolder);
            string safeMessage = (message ?? string.Empty).Replace('\r', ' ').Replace('\n', ' ');
            string line = string.Format(
                "{0:O}\t{1}\t{2}\t{3}{4}",
                DateTimeOffset.Now,
                level,
                Application.ProductVersion,
                safeMessage,
                Environment.NewLine);
            File.AppendAllText(Path.Combine(ApplicationFolder, "application.log"), line, Encoding.UTF8);
        }
    }
}
