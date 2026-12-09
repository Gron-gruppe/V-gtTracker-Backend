using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VægtTracker___Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SimpleIngredientController : ControllerBase
    {
        ISimpleIngredientRepository _repository;

        public SimpleIngredientController(ISimpleIngredientRepository repository)
        {
            _repository = repository;
        }

        // GET: api/<SimpleIngredientController>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet]
        public ActionResult<IEnumerable<SimpleIngredient>> Get()
        { 
            return Ok(_repository.GetAll());
        }

        [HttpGet("search")]
        public ActionResult<IEnumerable<SimpleIngredient>>
            Search([FromQuery] string term)
        {
            return Ok(_repository.Search(term));
        }
    }
}
