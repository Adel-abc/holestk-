using System.ComponentModel.DataAnnotations;

namespace final_revision.Models
{
    public class Subject
    {
        [Key]
        public int id { get; set; }
        [Required]
        [MaxLength(50)]
        public string name { get; set; }

        public string Description { get; set; }

        public List<TeacherModel>? teachers {  get; set; }   
    }
}
