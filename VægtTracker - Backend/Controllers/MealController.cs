using Backend_Classes.Models;
using Backend_Classes.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Backend_Classes.Interfaces;

namespace VægtTracker___Backend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]

    public class MealController : Controller
    {

        private readonly MealRepository _repo;
        private readonly IUserRepository _userRepo;

        public MealController(MealRepository repo, IUserRepository userRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
        }

        private int CurrentUserId
        {
            get
            {
                string? email = User.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? User.FindFirstValue(ClaimTypes.Email);

                User? user = _userRepo.GetAllUsers().FirstOrDefault(u => u.Email == email);
                if (user == null) throw new UnauthorizedAccessException();
                return user.Id;
            }
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public ActionResult<IEnumerable<Meal>> Get()
        {
            string? email = User.FindFirstValue(ClaimTypes.Email)
                         ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

            User? user = string.IsNullOrWhiteSpace(email)
                ? null
                : _userRepo.GetUserByEmail(email);

            if (user == null)
                return Unauthorized();

            return Ok(_repo.GetByUser(user.Id));
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost]
        public ActionResult<Meal> Post(CreateMealRequest request)
        {
            Meal meal = new()
            {
                Name = request.Name,
                Date = request.Date,
                MealItems = request.MealItems.Select(item => new MealItems
                {
                    Name = item.Name,
                    Grams = item.Grams,
                    Kcal = item.Kcal,
                    Protein = item.Protein,
                    Carbs = item.Carbs,
                    Fat = item.Fat
                }).ToList()
            };

            meal.UserId = CurrentUserId;     
            return Created("", _repo.Create(meal));
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPut("{id}")]
        public ActionResult<Meal> Put(int id, Meal meal)
        {
            meal.Id = id;
            meal.UserId = CurrentUserId;
            try { return Ok(_repo.Update(meal)); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
            => _repo.Delete(id, CurrentUserId) ? Ok() : NotFound();
    }

}
