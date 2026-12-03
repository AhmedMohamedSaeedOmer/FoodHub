using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FoodHub.Filters;

public class ActionTimingFilter : IAsyncActionFilter
{
    private readonly ILogger<ActionTimingFilter> _logger;

    public ActionTimingFilter(ILogger<ActionTimingFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var sw = Stopwatch.StartNew();

        var executed = await next();          

        sw.Stop();
        var action = context.ActionDescriptor.DisplayName;   

        context.HttpContext.Response.Headers["X-Action-Ms"] = sw.ElapsedMilliseconds.ToString();

        if (executed.Exception is not null && !executed.ExceptionHandled)
            _logger.LogWarning("{Action} threw after {Ms} ms", action, sw.ElapsedMilliseconds);
        else if (sw.ElapsedMilliseconds > 500)
            _logger.LogWarning("SLOW action {Action} took {Ms} ms", action, sw.ElapsedMilliseconds);
        else
            _logger.LogInformation("{Action} took {Ms} ms", action, sw.ElapsedMilliseconds);
    }
}
