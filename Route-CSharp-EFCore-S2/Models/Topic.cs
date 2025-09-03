using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S2.Models
{
    public class Topic
    {
        public int Top_Id { get; set; }
        public string Top_Name { get; set; }
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }

}
