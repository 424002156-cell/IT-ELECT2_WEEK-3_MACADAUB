using System.Globalization;

namespace Week3_IT_Elective
{
    public static class StudentInputValidator
    {
        public static bool TryCreate(string fullName, string course, string yearText, out Student student, out string error)
        {
            student = null;
            error = null;

            string normalizedName = (fullName ?? string.Empty).Trim();
            if (normalizedName.Length == 0)
            {
                error = "Enter a full name.";
                return false;
            }
            if (normalizedName.Length > 100)
            {
                error = "Full name must be 100 characters or fewer.";
                return false;
            }
            if (course != "IT" && course != "CS" && course != "Business" && course != "Engineering")
            {
                error = "Select a course from the list.";
                return false;
            }

            int yearLevel;
            if (!int.TryParse((yearText ?? string.Empty).Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out yearLevel))
            {
                error = "Enter a numeric year from 1 to 4.";
                return false;
            }
            if (yearLevel < 1 || yearLevel > 4)
            {
                error = "Year must be between 1 and 4.";
                return false;
            }

            student = new Student
            {
                FullName = normalizedName,
                Course = course,
                YearLevel = yearLevel
            };
            return true;
        }
    }
}
