using APIDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIDAL.Interfaces
{
    public interface ILeaveRepo
    {
        Task<Employee> GetEmpById(int empId);

        Task<LeaveRequest> AddLeaveReq(LeaveRequest req);

    }
}
