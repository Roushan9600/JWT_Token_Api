using JWT_Bearer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;

namespace JWT_Bearer.Filters {

    public class RequireAuthorization : IAuthorizationFilter {
        private readonly IConfiguration _configuration;
        private readonly string _bearerKey;

        public bool IsJWTrequired { get; set; }
        public RequireAuthorization(IConfiguration configuration, string bearerKey = null) {
            _configuration = configuration;
            _bearerKey = bearerKey;
        }
        public void OnAuthorization(AuthorizationFilterContext context) {
            // Check for authorization enabled

            bool authorizationEnabled = GlobalSettings.AuthorizationEnabled;
            if (!authorizationEnabled)
            {
                return;
            }


            //context.HttpContext.Items.Add("RequestId", Guid.NewGuid().ToString());
            context.HttpContext.Items["RequestId"] = Guid.NewGuid().ToString();
            string authHeader = context.HttpContext.Request.Headers["Authorization"].ToString();

            var defaultAuthorizationValue = GlobalSettings.AuthorizationBearer;

            // Read additional keys
            var bearerAuthorizeValues = new List<string>();
            if (!string.IsNullOrWhiteSpace(_bearerKey))
            {
                var bearerKeys = _bearerKey.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var key in bearerKeys)
                {
                    var value1 = _configuration.GetValue<string>(key);
                    if (!string.IsNullOrWhiteSpace(value1))
                    {
                        bearerAuthorizeValues.Add(value1);
                    }
                }
            }

            // Check request header
            if (context.HttpContext.Request.Headers.TryGetValue("Authorization", out var value) &&
                (value.First() == defaultAuthorizationValue || bearerAuthorizeValues.Contains(value.First())))
            {
                return;
            }

            // Public call => 403 Forbidden
            if (!string.IsNullOrWhiteSpace(_bearerKey))
            {
                context.Result = new ForbidResult();
            } else
            {
                // Invalid bearer => 401 Unauthorized
                context.Result = new UnauthorizedResult();
            }
        }
    }



    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class Authorization : TypeFilterAttribute {
        public Authorization() : base(typeof(RequireAuthorization)) {
        }
    }
}
