using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeBookMS.Models
{
    internal class Enrollment
    {
        [Key]
        public int E_id{ get; set; }

        [ForeignKey("C_id")]
        public int CourseID { get; set; }

        [ForeignKey("U_id")]
        public int UserID { get; set; }

    }
}
