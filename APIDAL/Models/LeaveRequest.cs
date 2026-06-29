using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace APIDAL.Models
{
    public class LeaveRequest
    {
        [Key]
        public int ReqId { get; set; }

        public int EmpId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; }
        [JsonIgnore]
        public Employee Emp { get; set; }
    }
}
