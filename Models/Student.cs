using System.ComponentModel.DataAnnotations;
namespace StudentApp.Models;
public class Student
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be 3-50 characters")]
    public string Name { get; set; }
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email")]
    public string Email { get; set; }
    [Required(ErrorMessage = "Course is required")]
    [StringLength(50)]
    public string Course { get; set; }
    [Range(1, 8, ErrorMessage = "Semester must be 1 to 8")]
    public int Semester { get; set; }
}
