using Microsoft.AspNetCore.Mvc;
using Microsoft.SqlServer.Server;
using Newtonsoft.Json.Serialization;

namespace JWT_Bearer.Controllers {
    public abstract class BaseApiController : ControllerBase {

        protected IActionResult JsonExt<T>(T content) {
            var jsonSerializerSettings = new Newtonsoft.Json.JsonSerializerSettings() {
                ContractResolver = new DefaultContractResolver {
                    NamingStrategy = new CamelCaseNamingStrategy { ProcessDictionaryKeys = true }
                }
            };
            return new JsonResult(content, jsonSerializerSettings);
        }

        protected IActionResult JsonExt2<T>(T content) {
            var jsonSerializerSettings = new Newtonsoft.Json.JsonSerializerSettings() {
                ContractResolver = new DefaultContractResolver {
                    NamingStrategy = new CamelCaseNamingStrategy { ProcessDictionaryKeys = true }
                }
            };
            return new JsonResult(content, jsonSerializerSettings);
        }

        protected IActionResult JsonExt3<T>(T content) {
            var jsonSerializerSettings = new Newtonsoft.Json.JsonSerializerSettings();

            return new JsonResult(content, jsonSerializerSettings);
        }

        protected BadRequestErrorMessageResult BadRequest(Exception error) {
            string message = "";
            var ex = error;
            while (ex != null)
            {
                message += string.Format("{0}: {1}\r\n", ex.ToString(), ex.Message);
                ex = ex.InnerException;
            }
            return new BadRequestErrorMessageResult(message);
        }


        protected bool ValidateTokenFromHeader() {
            try
            {
                var token = Request.Headers["token"];

                var secretKey = GlobalSettings.ValidToken;

                if (secretKey.ToLower().Equals(token.ToString().ToLower()))
                {
                    return true;
                }

                return false;
            } catch (Exception)
            {

                return false;
            }

            //USED  in controller
            //var isValid = ValidateTokenFromHeader();
            //if (!isValid)
            //{
            //    return Unauthorized();
            //}
        }




        protected string GetSFInstanceHeader() {
            try
            {
                var token = Request.Headers["instanceurl"];
                return token;
            } catch (Exception)
            {

                return null;
            }
        }

        protected string GetJwtTokenFromHeader() {
            var token = Request.Headers["token"];
            return token;

            //var jwttoken = Request.Headers["jwttoken"];
            //var result = token.ToString() ?? jwttoken.ToString();
        }


        protected string RequestId {
            get
            {
                object obj = null;
                HttpContext.Items.TryGetValue("RequestId", out obj);

                return obj.ToString();
            }
        }

        protected int BusinessUserId {
            get
            {
                object obj = null;
                // Request.Properties.TryGetValue("BusinessUserId", out obj);
                HttpContext.Items.TryGetValue("BusinessUserId", out obj);
                return Convert.ToInt32(obj);
            }
        }
    }

    public class BadRequestErrorMessageResult : BadRequestResult {
        public BadRequestErrorMessageResult(string message) {
            Message = message;
        }
        public string Message { get; set; }
    }
}
