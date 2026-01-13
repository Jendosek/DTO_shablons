using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DTO_shablons.Pages;

public class StudentProfile : PageModel
{
    public class StudentProfileDto
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public DateTime EnrollmentDateTime { get; set; }
        public int Course { get; set; }
        public double AverageGrade { get; set; }
        public string Faculty { get; set; } = string.Empty;
        public bool IsBudgetStudent { get; set; }
        public bool HasScholarship { get; set; }
        public bool IsGraduatingStudent { get; set; }
    }

    public StudentProfileDto Student { get; set; } = new();

    public void OnGet()
    {
        Student = new StudentProfileDto
        {
            StudentId = 1045,
            FullName = "Балакер Євгеній",
            BirthDate = new DateTime(2004, 5, 20),
            EnrollmentDateTime = new DateTime(2022, 9, 1, 9, 30, 0),
            Course = 4,
            AverageGrade = 92.5,
            Faculty = "Комп'ютерної інженерії",
            IsBudgetStudent = true,
            HasScholarship = true,
            IsGraduatingStudent = true
        };
    }
}