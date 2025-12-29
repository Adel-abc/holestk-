using System.ComponentModel.DataAnnotations;

namespace final_revision.DTOsFolder
{
    public class SubjectDto
    {
        public int id { get; set; }

        [Required]
        [MaxLength(50)]
        public string namee { get; set; }

        public string Descriptionn { get; set; }
    }
}
