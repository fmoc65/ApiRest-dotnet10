using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiRest.Model;
using ApiRest.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiRest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;
        public PersonController(IPersonService personService)
        {
            _personService = personService;
        }   

        [HttpGet]
        public IActionResult FindAll()
        {
            var persons = _personService.FindAll();
            return Ok(persons);
        }

        [HttpGet("{id}")]
        public IActionResult FindById(long id)
        {
            var person = _personService.FindById(id);
            if (person == null)
            {
                return NotFound();
            }   
            return Ok(person);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Person person)
        {
            var createdPerson = _personService.Create(person);
            return CreatedAtAction(nameof(FindById), new { id = createdPerson.Id }, createdPerson);
        }

        [HttpPut("{id}")]
        public IActionResult Update(long id, [FromBody] Person person)
        {
            
            var updatedPerson = _personService.Update(person);
            return Ok(updatedPerson);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(long id)
        {
            _personService.Delete(id);
            return NoContent();
        }
    }
}