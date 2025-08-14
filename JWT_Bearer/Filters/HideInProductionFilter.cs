using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace JWT_Bearer.Filters {
    public class HideInProductionFilter : IOperationFilter {
        private readonly IWebHostEnvironment _env;

        public HideInProductionFilter(IWebHostEnvironment env) {
            _env = env ?? throw new ArgumentNullException(nameof(env));
        }

        public void Apply(OpenApiOperation operation, OperationFilterContext context) {

            var hasAttribute = context.MethodInfo
           .GetCustomAttributes(true)
           .OfType<HideInProductionAttribute>()
           .Any();

            if (_env.IsProduction() && hasAttribute)
            {
                operation.Responses.Clear();
                operation.Responses.Add("200", new OpenApiResponse { Description = "Endpoint hidden in production" });
                operation.Deprecated = true; // Optionally mark as deprecated
            }


            //// Check if the environment is Production
            //if (_env.IsProduction())
            //{
            //    // Remove the operation in production
            //    context.ApiDescription.ActionDescriptor.EndpointMetadata.Clear();
            //}
        }
    }
}
