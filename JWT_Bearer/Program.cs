using JWT_Bearer;
using JWT_Bearer.Data;
using JWT_Bearer.Filters;
using JWT_Bearer.Repository;
using JWT_Bearer.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;


var builder = WebApplication.CreateBuilder(args);
GlobalSettings.Init(builder.Configuration);

// Add services to the container.
builder.Services.AddControllers();

// DB Context
builder.Services.AddDbContext<AppDbContext>(option =>
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository registration
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<JwtTokenHelperService>();
builder.Services.AddScoped<EmpService>();


// Filter DI registration (zaruri for constructor injection)
builder.Services.AddScoped<RequireAuthorization>();
builder.Services.AddScoped<RequireAuthorizationNew>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
ConfigureSwagger(builder.Services, builder.Environment);

var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
 {
     options.RequireHttpsMetadata = false;
     options.SaveToken = true;
     options.TokenValidationParameters = new TokenValidationParameters {
         ValidateIssuer = true,
         ValidateAudience = true,
         ValidateLifetime = true,
         ValidateIssuerSigningKey = true,
         ValidIssuer = jwt["Issuer"],
         ValidAudience = jwt["Audience"],
         IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]))
     };
 });



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//Agar global lagana ho to uncomment karo:
 //app.UseMiddleware<RequireAuthorization>(); // middleware style


app.UseAuthorization();

app.MapControllers();

app.Run();

#region (swagger ApiSecret and JwtToken)
static void ConfigureSwagger(IServiceCollection services, IWebHostEnvironment env) {
    services.AddSwaggerGen(c => {
        c.OperationFilter<HideInProductionFilter>(env);
        c.CustomSchemaIds(type => type.ToString());
        c.SwaggerDoc("v1", new OpenApiInfo { Title = "Jobrock Quiz API v1", Version = "v1" });

        // Bearer token definition
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme {
            Description = @"Authorization header using the Bearer scheme. <br/>
                      Enter 'Bearer' [space] and then your token in the text input below.
                      <br/> Example: 'Bearer 12345abcdef'",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        // JwtToken definition
        c.AddSecurityDefinition("JwtToken", new OpenApiSecurityScheme {
            Description = @"JWT user encrypted JwtToken header",
            Name = "JwtToken",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "ApiSecret"
        });

        //// CompanyCode definition
        //c.AddSecurityDefinition("CompanyCode", new OpenApiSecurityScheme {
        //    Description = @"Company Code encrypted header",
        //    Name = "CompanyCode",
        //    In = ParameterLocation.Header,
        //    Type = SecuritySchemeType.ApiKey,
        //    Scheme = "ApiSecret"
        //});

        // Security requirements
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
                    Scheme = "oauth2",
                    Name = "Bearer",
                    In = ParameterLocation.Header
                },
                new List<string>()
            }
            ,
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "JwtToken" },
                    Scheme = "oauth2",
                    Name = "JwtToken",
                    In = ParameterLocation.Header
                },
                new List<string>()
            }

            //,
            //{
            //    new OpenApiSecurityScheme
            //    {
            //        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "CompanyCode" },
            //        Scheme = "oauth2",
            //        Name = "CompanyCode",
            //        In = ParameterLocation.Header
            //    },
            //    new List<string>()
            //}
        });
    });
}
#endregion

