using System;
using System.Collections.Generic;
using System.Text;

namespace Student_Reports.Models
{
    class Student
    {
        public string Name { get; set; }
        public string Image { get; set; }
        public string RollNo { get; set; }
        public string Section { get; set; }
        public string Class { get; set; }
        public string StudentName { get; internal set; }
        public string Percentage { get; internal set; }
    }
}
