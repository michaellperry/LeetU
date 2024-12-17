using LeetU.Data.Context;
using LeetU.Data.Interfaces;
using LeetU.Data.Repositories;
using LeetU.Services;
using LeetU.Services.Interfaces;

//EVERYTHING STARTS HERE

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddSqlite<StudentContext>("DataSource=file:Student.db;Mode=ReadWrite");
builder.Services.AddScoped<IWritableRepository, Repository>();
builder.Services.AddTransient<IReadableRepository>(sp => sp.GetRequiredService<IWritableRepository>());
builder.Services.AddScoped<IStudentQueries, StudentQueries>();
builder.Services.AddScoped<IStudentCommands, StudentCommands>();
builder.Services.AddScoped<ICourseQueries, CourseQueries>();
builder.Services.AddScoped<ICourseCommands, CourseCommands>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
