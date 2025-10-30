using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeBookMS.Models
{
    internal class Course
    {
        [Key]
        public int C_id { get; set; }
        public string Cname { get; set; }

        [ForeignKey("U_id")]
        public string UserID { get; set; }
    }
}
