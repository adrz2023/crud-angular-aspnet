using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using MyCrudOp.Models;
using MyCrudOp.Service;

namespace MyCrudOp.Controllers
{
    [ApiController]
    [Route("api/jhjh")]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _studentService;

        public StudentController(StudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public ActionResult<List<Student>> GetStudents  ()
        {
            var students = _studentService.GetStudent();
            return Ok(students);
        }
    }
}