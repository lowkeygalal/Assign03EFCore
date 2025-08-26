using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign03EFCore.Models
{
    internal class Instructor
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public string Address { get; set; }

        public decimal HourRateBonus { get; set; }

        

        public ICollection<Course_Inst?> Course_Instructors { get; set; }=new HashSet<Course_Inst?>();
        
        public Department department { get; set; }
        public int Dept_ID { get; set; }

        
    }
}
