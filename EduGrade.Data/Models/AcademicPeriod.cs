
using System;
using System.Collections.Generic;
using System.Text;

namespace EduGrade.Data.Models
{
    public class AcademicPeriod
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
