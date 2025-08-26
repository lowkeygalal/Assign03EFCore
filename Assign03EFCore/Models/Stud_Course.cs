using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Assign03EFCore.Models
{
    [PrimaryKey(nameof(Stud_ID), nameof(Course_ID))]
    internal class Stud_Course
    {
        public Student Student { get; set; }
        public int Stud_ID { get; set; }
        public Course Course { get; set; }
        public int Course_ID { get; set; }

        public int Grade { get; set; }

    }
}
