using EFC_ASS;
using EFC_ASS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_ASSi_01.Configurations
{
    public class InstructorCourse_config : IEntityTypeConfiguration<Course_Inst>
    {
        public void Configure(EntityTypeBuilder<Course_Inst> builder)
        {
           builder.HasKey(ci=>new { ci.CourseId, ci.InstructorId                                                                    });
        }
    }
}
