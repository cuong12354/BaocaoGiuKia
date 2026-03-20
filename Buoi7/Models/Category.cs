using System.ComponentModel.DataAnnotations;

namespace Buoi7.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Mối quan hệ 1-N: 1 Danh mục có nhiều Học phần
        public ICollection<Course>? Courses { get; set; }
    }
}
