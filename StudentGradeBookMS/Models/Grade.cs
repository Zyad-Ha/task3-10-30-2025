using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeBookMS.Models
{
    internal class Grade
    {
        [Key]
        public int G_id { get; set; }

        [ForeignKey("E_id")]
        public int EnrollmentID { get; set; }
        
        public string? AssignmentName { get; set; }

        public decimal? Score { get; set;}
        public decimal? MaxScore { get; set;}
        
        
                

    }
}
