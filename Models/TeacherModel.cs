using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;

namespace final_revision.Models
{
    public class TeacherModel
    {
        [Key]
        public int id { get; set; }
        [Required]
        [MaxLength(100)]    
        public string name { get; set; }
        [Required]
        [EmailAddress]
        public string email { get; set; }
        [Phone]
        public string phone { get; set; }

        public List<StudentModel>? students { get; set; }

        public int SubjectID { get; set; }
        [ForeignKey(nameof(SubjectID))]
        public Subject? Subject { get; set; }

    }
}
