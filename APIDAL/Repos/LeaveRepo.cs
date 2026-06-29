using APIDAL.Interfaces;
using APIDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace APIDAL.Repos
{
    public class LeaveRepo : ILeaveRepo
    {
        private readonly AppDatabase _db;

        public LeaveRepo(AppDatabase db)
        {
            _db = db;
        }
        public async Task<Employee> GetEmpById(int EmpId)
        { 
            return await _db.Employees.Include(x => x.LeaveRequests).FirstOrDefaultAsync(x => x.EmpId == EmpId);
        }
        public async Task<LeaveRequest> AddLeaveReq(LeaveRequest req)
        {
            var emp = await _db.Employees
                .Include(e => e.LeaveRequests)
                .FirstOrDefaultAsync(e => e.EmpId == req.EmpId);

            if (emp == null)
                throw new Exception("Employee not found.");

            
            if (req.EndDate.Date < req.StartDate.Date)
                throw new Exception("End Date cannot be earlier than Start Date.");
            
            if (req.StartDate.Date < DateTime.Today)
                throw new Exception("Past leave requests are not allowed.");

            
            int totalDays = (req.EndDate.Date - req.StartDate.Date).Days + 1;

            if (totalDays > emp.LeaveBalance)
            { 
                req.Status = "Rejected";
                _db.LeaveRequests.Add(req);
                await _db.SaveChangesAsync();
                throw new Exception("Insufficient leave balance.");
            }
            
            bool overlap = emp.LeaveRequests.Any(x =>
                (x.Status == "Pending" || x.Status == "Approved") &&
                req.StartDate.Date <= x.EndDate.Date &&
                req.EndDate.Date >= x.StartDate.Date);
            if (overlap)
                throw new Exception("Leave dates overlap with an existing leave request.");

            
            emp.LeaveBalance -= totalDays;

            
            req.Status = "Pending";

            _db.LeaveRequests.Add(req);

            await _db.SaveChangesAsync();

            return req;
        }
    }
}
