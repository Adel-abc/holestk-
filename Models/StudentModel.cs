using System.ComponentModel.DataAnnotations;

namespace final_revision.Models
{
    public class StudentModel
    {
        [Key]
        public int StudentID { get; set; }
        [Required]
        [MaxLength(100)]
        public string  StudentName { get; set; }
        [Required]
        [EmailAddress]
        public string StudentEmail { get; set; }

        public List<TeacherModel>? teachers { get; set; }

        public Laptop? laptop { get; set; }
    }
}
