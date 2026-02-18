using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;
using StudentApi.Services;

namespace StudentApi.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService service;

        public StudentsController(StudentService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(service.GetAll());
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            return Ok(service.Add(student));
        }
        [HttpGet("error")]
        public IActionResult Error()
        {
            throw new Exception("Test error");
        }

    }
}
