using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIDAL.Models
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }

        public string EmpName { get; set; }

        public int LeaveBalance { get; set; }

        public ICollection<LeaveRequest> LeaveRequests { get; set; }
    }
}
