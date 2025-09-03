using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S2.Models
{
    public class Stud_Course
    {
        public int St_Id { get; set; }
        public int Crs_Id { get; set; }

        [Range(0, 100)]
        public int Grade { get; set; }

        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}
