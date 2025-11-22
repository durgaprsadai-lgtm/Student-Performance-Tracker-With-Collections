using System;
using System.ComponentModel.DataAnnotations;

namespace StudentPerformanceWeb.Models
{
    public class Student
    {
        // Static variable
        public static int TotalStudents = 0;

        // Read-only variable
        public readonly string SchoolName = "ABC High School";

        // Constant variable (boundary)
        public const int MaxMarks = 100;

        // Instance variables (with validation)
        [Required]
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, MaxMarks)]
        public float MathMarks { get; set; }

        [Range(0, MaxMarks)]
        public float ScienceMarks { get; set; }

        [Range(0, MaxMarks)]
        public float EnglishMarks { get; set; }

        public Student()
        {
            TotalStudents++;
        }

        public float CalculateAverage()
        {
            // Local variable
            float avg = (MathMarks + ScienceMarks + EnglishMarks) / 3;
            return avg;
        }

        public string GetGrade()
        {
            float avg = CalculateAverage();
            string grade;

            // if, else if, nested if
            if (avg >= 90)
            {
                if (avg > 95)
                    grade = "A+";
                else
                    grade = "A";
            }
            else if (avg >= 75)
                grade = "B";
            else if (avg >= 60)
                grade = "C";
            else
                grade = "D";

            return grade;
        }

        public string GetRemarks()
        {
            // switch
            switch (GetGrade())
            {
                case "A+": return "Outstanding!";
                case "A": return "Excellent!";
                case "B": return "Very Good!";
                case "C": return "Good.";
                default: return "Needs Improvement.";
            }
        }
    }
}
