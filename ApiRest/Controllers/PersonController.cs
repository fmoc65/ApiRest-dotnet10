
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
        private ILogger<PersonController> _logger;

        public PersonController(IPersonService personService, ILogger<PersonController> logger)
        {
            _personService = personService;
            _logger = logger;
        }   

        [HttpGet]
        public IActionResult FindAll()
        {
            _logger.LogInformation("Retrieving all persons");
            var persons = _personService.FindAll();
            return Ok(persons);
        }

        [HttpGet("{id}")]
        public IActionResult FindById(long id)
        {
            _logger.LogInformation("Retrieving person with ID: {0}", id);
            var person = _personService.FindById(id);
            if (person == null)
            {
                _logger.LogWarning("Person with ID: {0} not found", id);
                return NotFound();
            }   
            return Ok(person);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Person person)
        {
            _logger.LogInformation("Creating a new person");
            var createdPerson = _personService.Create(person);
            return CreatedAtAction(nameof(FindById), new { id = createdPerson.Id }, createdPerson);
        }

        [HttpPut("{id}")]
        public IActionResult Update(long id, [FromBody] Person person)
        {
            _logger.LogInformation("Updating a person");
            var updatedPerson = _personService.Update(person);
            if (updatedPerson == null)
            {
                _logger.LogError("Person with ID: {0} not found for update", id);
                return NotFound();
            }   
            return Ok(updatedPerson);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(long id)
        {
            _logger.LogInformation("Deleting a person");
            _personService.Delete(id);
            return NoContent();
        }
    }
}