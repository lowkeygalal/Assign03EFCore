using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign03EFCore.Models
{
    internal class Student
    {

        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }

        public string Address { get; set; }

        [Range(18, 60)]
        public int Age { get; set; }

        public Department Department { get; set; }  
        public int Dept_Id { get; set; }

        public ICollection<Stud_Course> Students { get; set; }=new HashSet<Stud_Course>();



    }
}
