using JWT_Bearer.Filters;
using JWT_Bearer.Models;
using JWT_Bearer.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Bearer.Controllers
{
    [Route("api/v1")]
    [ApiController]
    public class UserController : ControllerBase {
        private readonly IUserRepository _repository;
        public UserController(IUserRepository repository) {
            _repository = repository;
        }


        [HttpGet]
        [Route("get/user/{id}")]
        //[Authorization]
        [RequireAuthorizationNew]
        public IActionResult GetUser(int id) {
            var user = _repository.GetUserById(id);
            if (user == null)
                return NotFound(new { Message = "User not found" });
            return Ok(user);
        }


        [HttpPost]
        [Route("upsert/user")]
        [RequireAuthorizationNew]
        public IActionResult UpsertUser( Users value) {
            var createdUser = _repository.AddUser(value);
            return Ok(new { userId = createdUser.Id });
        }
    }
}
