using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_ASS.Models
{
    public class Course
    {

        public int Id { get; set; }
        public string? Duration { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public int Top_ID { get; set; }

        [ForeignKey(nameof (Topic))]
        public int? TopicId { get; set; }

        public Topic Topic { get; set; }

        public ICollection<Stud_Course> Stud_Course { get; set; } = new HashSet<Stud_Course>();

        public ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();
    }
}
