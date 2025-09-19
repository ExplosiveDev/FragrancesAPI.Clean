using Fragrances.Application.Services;
using Fragrances.Infrastructure;
using Fragrances.Persistence;
using Fragrances.Persistence.Mapper;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(nameof(JwtOptions)));


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


//User service
builder.Services.AddScoped<IUserService, UserService>();

//Jwt provider
builder.Services.AddScoped<IJwtProvider, JwtProvider>();

//Password hasher
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

//Data Access
builder.Services.AddDataAccess(builder.Configuration);

//Mappers
builder.Services.AddAutoMapper(cfg => { },
    typeof(DataBaseMapper).Assembly);


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
