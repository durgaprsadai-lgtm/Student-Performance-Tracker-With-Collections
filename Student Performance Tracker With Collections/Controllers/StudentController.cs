using Microsoft.AspNetCore.Mvc;
using StudentPerformanceWeb.Models;
using System.Collections.Generic;
using System.Text;

namespace StudentPerformanceWeb.Controllers
{
    public class StudentController : Controller
    {
        // In-memory store
        private static readonly List<Student> students = new List<Student>();

        public IActionResult Index()
        {
            return View(students);
        }

        public IActionResult Create()
        {
            return View(new Student());
        }

        [HttpPost]
        public IActionResult Create(Student s)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // var and dynamic keywords
                    var studentName = s.Name;
                    dynamic tag = s.CalculateAverage() >= 90 ? "Top Performer" : "Regular";

                    // Implicit type casting (float -> double)
                    double avgDouble = s.CalculateAverage();

                    // Explicit type casting (double -> int)
                    int rounded = (int)avgDouble;

                    // Boxing and Unboxing
                    object boxed = rounded;
                    int unboxed = (int)boxed;

                    // Guard checks with throw
                    if (s.MathMarks < 0 || s.ScienceMarks < 0 || s.EnglishMarks < 0)
                        throw new System.ArgumentOutOfRangeException("Marks cannot be negative.");

                    if (s.MathMarks > Student.MaxMarks || s.ScienceMarks > Student.MaxMarks || s.EnglishMarks > Student.MaxMarks)
                        throw new System.ArgumentOutOfRangeException($"Marks cannot exceed {Student.MaxMarks}.");

                    // Demonstration: small loops (while, do-while)
                    int i = 0;
                    while (i < 1) { i++; }  // simple while usage
                    int j = 0;
                    do { j++; } while (j < 1); // simple do-while usage

                    // StringBuilder summary
                    var sb = new StringBuilder();
                    sb.AppendLine($"Added: {studentName} ({tag})");
                    sb.AppendLine($"Average (double): {avgDouble:F2}");
                    sb.AppendLine($"Rounded (boxed/unboxed): {unboxed}");
                    TempData["Summary"] = sb.ToString();

                    students.Add(s);
                    return RedirectToAction("Index");
                }

                return View(s);
            }
            catch (System.Exception ex)
            {
                // try-catch + show the error; rethrow would be 'throw;'
                TempData["Error"] = ex.Message;
                return View(s);
            }
        }
    }
}
