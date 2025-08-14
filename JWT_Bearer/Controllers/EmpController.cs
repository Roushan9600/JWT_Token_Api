using JWT_Bearer.Filters;
using JWT_Bearer.Models;
using JWT_Bearer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Bearer.Controllers {
    [Route("api/Emp")]
    [ApiController]
    public class EmpController : BaseApiController {
        private readonly EmpService _empService;
        public EmpController(EmpService empService) { 
            _empService = empService; 
        }


        [HttpPost]
        [Route("upsert")]
        [RequireAuthorizationNew]
        public IActionResult UpsertUser(Emp value) {
            _empService.RegisterNewUser(value);
            return Ok();
        }


        [HttpPost]
        [Route("login")]
        [RequireAuthorizationNew]
        public IActionResult Login(string userName, string userPassword) {

            //var isValid = ValidateTokenFromHeader();
            //if (!isValid)
            //{
            //    return Unauthorized();
            //}

            var jwtToken = _empService.Userlogin(userName, userPassword);
            return Ok(new { isSucces = jwtToken });
        }



    }
}
