using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Walks.Api.Controllers
{
    //https://localhost:portnumber/api/students
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        //https://localhost:portnumber/api/students
        [HttpGet] 
        public IActionResult GetAllStudents()
        {
            string[] studentName = new string[] { "sara", "aida", "ali" };
            return Ok(studentName);
        }
    }
}
