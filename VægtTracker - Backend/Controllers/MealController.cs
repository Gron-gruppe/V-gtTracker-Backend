using Backend_Classes.Models;
using Backend_Classes.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Backend_Classes.Interfaces;

namespace VægtTracker___Backend.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]

public class MealController : Controller
{

    private readonly MealRepository _mealRepo;

    private readonly MealItemsRepository _mealItemsRepository;
    private readonly IUserRepository _userRepo;

    public MealController(MealRepository mealRepository, MealItemsRepository mealItemsRepository, IUserRepository userRepo)
    {
        _mealRepo = mealRepository;
        _mealItemsRepository = mealItemsRepository;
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

        return Ok(_mealRepo.GetByUser(user.Id));
    }

    [HttpGet]
    [Route("/GetDailyCalories/{email}")]
    public ActionResult<GetDailyCaloriesResponse> GetDailyCalories(string email) {
        User user = _userRepo.GetUserByEmail(email);
        return new GetDailyCaloriesResponse( _mealRepo.GetDailyCaloriesOfUser(user.Id));
    }

    [HttpPost]
    public ActionResult<Meal> Post([FromBody] Meal meal)
    {
        if (meal.MealItems == null || meal.MealItems.Count == 0)
        {
            return BadRequest("Måltidet indeholder ingen ingredienser.");
        }

        meal.UserId = CurrentUserId;

        Meal createdMeal = _mealRepo.Create(meal);

        return StatusCode(
            StatusCodes.Status201Created,
            createdMeal
        );
    }

    [HttpPut("{id}")]
    public ActionResult<Meal> Put(int id, Meal meal)
    {
        meal.Id = id;
        meal.UserId = CurrentUserId;
        try { return Ok(_mealRepo.Update(meal)); }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
        => _mealRepo.Delete(id, CurrentUserId) ? Ok() : NotFound();
}


public class GetDailyCaloriesRequest
{
    public string email { get; set; }
}

public class GetDailyCaloriesResponse
{
    public GetDailyCaloriesResponse(double totalCalories)
    {
        TotalCalories = totalCalories;
    }

    public double TotalCalories { get; set; }
}