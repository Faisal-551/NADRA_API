using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NADRA_API.Controllers
{
    [Authorize(Roles = "DepartmentOfficer")]
    [ApiController]
    [Route("api/department")]
    public class DepartmentController : ControllerBase
    {
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("Department Officer Access Granted");
        }
    }
}
