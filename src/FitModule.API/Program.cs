using FitModule.API;
using FitModule.Members;
using FitModule.Scheduling;
using FitModule.Billing;
using FitModule.Communication;
using FitModule.Members.Contracts;
using FitModule.Members.Handlers;
using FitModule.Billing.Contracts;
using FitModule.Communication.Contracts;
using FitModule.Scheduling.Contracts;

var builder = WebApplication.CreateBuilder(args);

// Register Modules
builder.Services.AddSingleton<IMemberService, MemberService>();
builder.Services.AddSingleton<ISchedulingService, SchedulingService>();
builder.Services.AddSingleton<IBillingService, BillingService>();
builder.Services.AddSingleton<ICommunicationService, CommunicationService>();

// Register MediatR
builder.Services.AddMediatR(cfg => { cfg.RegisterServicesFromAssembly(typeof(PaymentFailedEventHandler).Assembly); });

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapEndpoints();

app.Run();

// DTOs for Minimal API
record ReserveSpotRequest(Guid UserId, Guid ClassId);

record PaymentRequest(Guid UserId, decimal Amount);

public partial class Program
{
}
