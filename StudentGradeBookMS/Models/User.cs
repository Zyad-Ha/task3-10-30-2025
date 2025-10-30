using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeBookMS.Models
{
    internal class User
    {
        [Key]
        public int U_id{ get; set; }
        public string? Uname { get; set; }
        public string? password{ get; set; }
        public string? Email { get; set; }
        public string? role { get; set; }

    }
}
