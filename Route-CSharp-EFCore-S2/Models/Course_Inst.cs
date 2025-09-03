using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S2.Models
{
    public class Course_Inst
    {
        public int Crs_Id { get; set; }
        public int Ins_Id { get; set; }

        public string Evaluation { get; set; }

        public Course Course { get; set; }
        public Instructor Instructor { get; set; }
    }
}
