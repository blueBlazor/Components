using GridComponent.Components.Grid.Services;
using GridComponent.Components.Grid.States;

namespace GridComponent.Components.Grid.Helper
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;

    namespace GridComponent.Components.Grid.Helper
    {
        [AttributeUsage(AttributeTargets.Method)]
        public sealed class GridRequestAttribute : ActionFilterAttribute
        {
            public override async Task OnActionExecutionAsync(
                ActionExecutingContext context,
                ActionExecutionDelegate next)
            {
                // De GridRequest staat op de executing context
                var request = context.ActionArguments.Values
                    .OfType<GridRequest>()
                    .FirstOrDefault();

                // Controller/action uitvoeren
                var executedContext = await next();

                if (request is null)
                    return;

                if (executedContext.Result is not ObjectResult objectResult)
                    return;

                if (objectResult.Value is not IQueryable query)
                    return;

                var method = typeof(GridQueryBuilder)
                    .GetMethod(nameof(GridQueryBuilder.Apply));

                if (method is null)
                {
                    throw new InvalidOperationException(
                        "GridQueryBuilder.Apply niet gevonden.");
                }

                var genericMethod = method.MakeGenericMethod(
                    query.ElementType);

                var result = genericMethod.Invoke(
                    null,
                    [query, request]);

                objectResult.Value = result;
            }
        }
    }


    //[HttpPost]
    //    [GridRequest]
    //    public IQueryable<Customer> GetAllCustomers(
    //GridRequest request)
    //    {
    //        return db.Customers;
    //    }

}
