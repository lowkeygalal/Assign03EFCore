using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign03EFCore.Models
{
    internal class Course
    {

        public int Id { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
       

        public ICollection<Stud_Course?> Courses { get; set; }=new HashSet<Stud_Course?>();

        public Topic Topic { get; set; }
        public int Top_ID { get; set; }

        public ICollection<Course_Inst> CourseInstructors { get; set; } =new HashSet<Course_Inst>();

    }
}
