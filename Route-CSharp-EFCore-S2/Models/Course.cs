using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S2.Models
{
    public class Course
    {
        public int Crs_Id { get; set; }

        public string Crs_Name { get; set; }

        public string? Description { get; set; }

        public int Duration { get; set; }

        public int Top_Id { get; set; }
        public int Dept_Id { get; set; }

        public Topic Topic { get; set; }
        public Department Department { get; set; }

        public ICollection<Course_Inst> Course_Insts { get; set; } = new HashSet<Course_Inst>();
        public ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();
    }

}
