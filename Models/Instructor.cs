using EFC_ASS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_ASS
{
    public class Instructor
    {
        public int Id { get; set; }

        public string ? Name { get; set; }

        public decimal Bouns { get; set; }

        public decimal Salary { get; set; }

        public string? Address { get; set; }

        public decimal HourRate { get; set; }
        
        [InverseProperty(nameof(Department.Manager))]
        public Department DepartmentManager { get; set; }

        [ForeignKey(nameof(Work))]
        public int DeptID { get; set; }

        [InverseProperty(nameof(Department.instructors))]
        public Instructor Work { get; set; }

        public ICollection<Course_Inst>Course_Insts { get; set; }= new HashSet<Course_Inst>();


    }
}
