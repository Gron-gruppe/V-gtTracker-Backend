using Backend_Classes.Interfaces;
using Backend_Classes.Models;
using Backend_Classes.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace VægtTracker___Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private IUserRepository _repo;

    public UserController(IUserRepository repo)
    {
        _repo = repo;
    }

    [Authorize]
    [HttpGet]
    public IEnumerable<User> Get()
    {
        return _repo.GetAllUsers();
    }

    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost("CreateUser")]
    public ActionResult<User> Post(User newUser)
    {
        try
        {
            _repo.Create(newUser);

            return Created("",newUser);

        }
        catch (ArgumentException ex) { 
            return BadRequest(ex.Message);
        }
    }
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("DeleteUser")]
    public ActionResult<bool> Delete(int id)
    {
        bool result = _repo.Delete(id);
        if (!result)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPut("UpdateUser")]
    public ActionResult<User> Update(User updatedUser)
    {
        try
        {
            User result = _repo.Update(updatedUser);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [Authorize]
    [HttpGet("CalorieGoal")]
    public ActionResult<int?> GetCalorieGoal()
    {
        string? email = User.FindFirst(ClaimTypes.Email)?.Value;

        if (string.IsNullOrEmpty(email))
            return Unauthorized();

        User user = _repo.GetUserByEmail(email);

        if (user == null)
            return NotFound();

        return Ok(user.CalorieGoal);
    }

    [Authorize]
    [HttpPut("CalorieGoal")]
    public ActionResult SaveCalorieGoal([FromBody] UpdateCalorieGoalRequest request)
    {
        if (request.CalorieGoal is < 1 or > 10000)
            return BadRequest("Kaloriemålet skal være mellem 1 og 10000.");

        string? email = User.FindFirst(ClaimTypes.Email)?.Value;

        if (string.IsNullOrEmpty(email))
            return Unauthorized();

        User user = _repo.GetUserByEmail(email);

        if (user == null)
            return NotFound();

        user.CalorieGoal = request.CalorieGoal;
        _repo.Update(user);

        return Ok(new { calorieGoal = user.CalorieGoal });
    }
}

public class UpdateCalorieGoalRequest
{
    public int? CalorieGoal { get; set; }
}
