using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace final_revision.Models
{
    public class Laptop
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Model { get; set; }
        public int StudentID { get; set; }
        [ForeignKey(nameof(StudentID))]     
        public StudentModel Student { get; set; }
        
    }
}
