using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign03EFCore.Models
{
    [PrimaryKey(nameof(inst_ID), nameof(Course_ID))]
    internal class Course_Inst
    {
        
        public Instructor instructor { get; set; }
        public int inst_ID { get; set; }

        public Course course { get; set; }
        public int Course_ID { get; private set; }

        public string Evaluate { get; set; }
    }
}
