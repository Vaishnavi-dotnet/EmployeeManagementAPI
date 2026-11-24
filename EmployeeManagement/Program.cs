
using EmployeeManagement.Business;
using EmployeeManagement.DataAccess;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Business Layer
builder.Services.AddBusiness();

// Register Data Access Layer
builder.Services.AddDataAccess(builder.Configuration);

var app = builder.Build();

// Configure HTTP pipeline
//to use swagger only in development environment, uncomment the following lines
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
