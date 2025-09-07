using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_ASS
{
    public class Department
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Ins_ID { get; set; }
       public DateTime HiringDate { get; set; }

        public ICollection<Student> students { get; set; } = new HashSet<Student>();

        [ForeignKey(nameof(Manager))]
        public int ManagerID { get; set; }
     
        public Instructor Manager { get; set; }
       
        public ICollection<Instructor>instructors { get; set; } = new HashSet<Instructor>();
      
    }
}
