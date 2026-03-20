using System.ComponentModel.DataAnnotations;

namespace Buoi7.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        // --- THÊM DÒNG NÀY ---
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
    }
}