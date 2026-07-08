using System;
using System.Collections.Generic;
using System.Text;

namespace Student_Reports.Models
{
    public class TotalStudents
    {
        public string? StudentName { get; set; }
        public string? RollNo { get; set; }
        public string? Status { get; set; }
        public string? button { get; set; }


        public Color StatusColor
        {
            get
            {
                return Status switch
                {
                    "Present" => Color.FromArgb("#66C27A"),
                    "Absent" => Color.FromArgb("#F16B6B"),
                    "Leave" => Color.FromArgb("#F5B65A"),
                    _ => Color.FromArgb("#222222"),
                };
            }
        }
    }
}
