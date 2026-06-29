using APIDAL.Interfaces;
using APIDAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMngtSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        public readonly ILeaveRepo _repo;
        public LeaveController(ILeaveRepo repo)
        {
            _repo = repo;
        }
        [HttpGet("GetEmpById/{Id}")]
        public async Task<IActionResult> GetEmpById(int Id)
        {
            if (Id <= 0)
                return BadRequest("Invalid Employee Id.");
            var emp = await _repo.GetEmpById(Id);
            if (emp == null)
                return NotFound();
            return Ok(emp);
        }
        [HttpPost("SubmitLeaveReq")]
        public async Task<IActionResult> SubmitLeaveReq([FromBody] Request obj)
        {

                var req = new LeaveRequest
                {
                    EmpId = obj.EmpId,
                    StartDate = obj.StartDate,
                    EndDate = obj.EndDate,
                    Reason = obj.Reason,
                    //Status = "Pending"
                };
                try
                {
                    var res = await _repo.AddLeaveReq(req);
                    return Ok(res);
                }
                catch (Exception ex)
                { 
                    return BadRequest(ex.Message);
                }
        }
    }
}
