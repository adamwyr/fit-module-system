using FitModule.Billing.Contracts;
using FitModule.Members;
using FitModule.Members.Contracts;
using FitModule.Scheduling.Contracts;

namespace FitModule.API;

/// <summary>
/// Register endpoints
/// </summary>
public static class EndpointsDefinition
{
    /// <summary>
    /// Map endpoints
    /// </summary>
    /// <param name="app"></param>
    public static void MapEndpoints(this WebApplication app)
    {
        app.MapGet("/members/{userId:guid}", (Guid userId, IMemberService memberService) =>
            {
                var profile = memberService.GetProfile(userId);
                return profile == null ? Results.NotFound(profile) : Results.Ok(profile);
            })
            .WithName("GetMemberProfile");

        app.MapPost("/scheduling/reserve", (ReserveSpotRequest req, ISchedulingService schedulingService) =>
            {
                var success = schedulingService.ReserveSpot(req.UserId, req.ClassId);
                return success ? Results.Ok("Spot reserved.") : Results.BadRequest("Reservation failed.");
            })
            .WithName("ReserveSpot");

        app.MapPost("/billing/pay", async (PaymentRequest req, IBillingService billingService) =>
            {
                await billingService.ProcessPaymentAsync(req.UserId, req.Amount);
                return Results.Ok(
                    "Payment processed. Check logs for details (or if it failed and triggered a suspension event).");
            })
            .WithName("ProcessPayment");

        app.MapGet("/billing/balance/{userId:guid}", (Guid userId, IBillingService billingService) =>
            {
                var balance = billingService.GetAccountBalance(userId);
                return Results.Ok(new { UserId = userId, Balance = balance });
            })
            .WithName("GetBalance");
    }
}