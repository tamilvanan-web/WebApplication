using System.ComponentModel.DataAnnotations;

namespace WebApplication.Models
{
    public class Students
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? subject { get; set; }

        [Required]
        public int marks { get; set; }
    }
}
