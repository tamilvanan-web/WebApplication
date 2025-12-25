using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication.Database;
using WebApplication.Models;

namespace StudentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentContext _dbcontext;

        public StudentController(StudentContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public IActionResult Create([FromBody]Students students)
        {
            _dbcontext.Students.Add(students);
            _dbcontext.SaveChanges();
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet]

        public IActionResult Insert()
        {
            var data = _dbcontext.Students.ToList();
            return Ok(data);

        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet]
        [Route("Details")]

        public IActionResult Insert(int id)
        {
            var data = _dbcontext.Students.FirstOrDefault(x=> x.Id == id);

            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        [HttpPut]

        public IActionResult Update([FromBody] Students students)
        {
            _dbcontext.Students.Update(students);
            _dbcontext.SaveChanges();
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        [HttpDelete]

        public IActionResult Delete(int id)
        {
            if (id == 0)
            {
               return BadRequest();
            }

            var data = _dbcontext.Students.FirstOrDefault(x => x.Id == id);

            if(data == null)
            {
                return NotFound();
            }
            _dbcontext.Students.Remove(data);
            _dbcontext.SaveChanges();
            return NoContent();


        }

        


    }
}
