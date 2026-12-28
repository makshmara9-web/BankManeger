using BankManeger.Data;
using BankManeger.Patterns.ChainOfResponsibility;
using BankManeger.Patterns.Facade;
using BankManeger.Patterns.FacadeCreditHtml;
using BankManeger.Repositories;
using BankManeger.Repositories.AditionalInfoClient;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSingleton<DataBase>();
builder.Services.AddScoped<IBankClientRepository, BankClientRepository>();
builder.Services.AddControllers();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));


builder.Services.AddScoped<Approver>(sp =>
{
    var CheckingForCompleteness = new CheckingForCompleteness();
    var CheckForAnExcessivelyLargeLoan = new CheckForAnExcessivelyLargeLoan();

    CheckingForCompleteness.Setnext(CheckForAnExcessivelyLargeLoan);
    CheckForAnExcessivelyLargeLoan.Setnext(null);


    return CheckingForCompleteness;
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
 p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));


builder.Services.AddScoped<IDashboardFacade, ClientDashboardFacade>();
builder.Services.AddScoped<ICreditRepository, CreditRepository>();
builder.Services.AddScoped<ICreditPersonRepository, CreditPersonRepository>();
builder.Services.AddScoped<IcreatCredit, CreatCredit>();
builder.Services.AddScoped<IconcretCredit, ClientConcretCreditFacade>();      
builder.Services.AddScoped<IAditionalInfo, AditionalInfo>();



var app = builder.Build();

app.UseCors();
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();

