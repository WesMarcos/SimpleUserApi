using Microsoft.AspNetCore.Mvc;
using SimpleUserApi.Models;
namespace SimpleUserApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    [HttpGet]
  public ActionResult<IEnumerable<User>> Get()
    {
    var users = new List<User>
    {
      new User { Id = 1, Name = "Alice", Email = "alice@email.com" },
      new User { Id = 2, Name = "Bob", Email = "bob@email.com" },
      new User { Id = 3, Name = "Charlie", Email = "charlie@email.com" }
      };
        return Ok(users);
    }
}
