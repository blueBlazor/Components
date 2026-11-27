using GridComponent.Components.Grid.States;
using System.Linq.Expressions;

namespace GridComponent.Components.Grid.Services
{
    public static class GridQueryBuilder
    {
        public static IQueryable<T> Apply<T>(
            IQueryable<T> query,
            GridRequest request)
        {
            query = ApplyFilters(query, request.Filters);

            query = ApplySorting(query, request.Sorts);

            query = ApplyPaging(
                query,
                request.Page,
                request.PageSize);

            return query;
        }

        private static IQueryable<T> ApplyFilters<T>(
            IQueryable<T> query,
            IEnumerable<FilterState> filters)
        {
            foreach (var filter in filters)
            {
                query = ApplyFilter(query, filter);
            }

            return query;
        }

        private static IQueryable<T> ApplyFilter<T>(
            IQueryable<T> query,
            FilterState filter)
        {
            var parameter = Expression.Parameter(
                typeof(T),
                "x");

            var property = BuildPropertyExpression(
                parameter,
                filter.Field);

            if (property is null)
                throw new InvalidOperationException(
                    $"Property '{filter.Field}' bestaat niet op type '{typeof(T).Name}'.");

            var propertyType = property.Type;

            var underlyingType =
                Nullable.GetUnderlyingType(propertyType)
                ?? propertyType;

            Expression body;

            switch (filter.Operator)
            {
                case FilterOperator.IsNull:

                    body = Expression.Equal(
                        property,
                        Expression.Constant(
                            null,
                            propertyType));

                    break;

                case FilterOperator.IsNotNull:

                    body = Expression.NotEqual(
                        property,
                        Expression.Constant(
                            null,
                            propertyType));

                    break;

                case FilterOperator.Contains:

                    body = BuildStringMethodCall(
                        property,
                        nameof(string.Contains),
                        filter.Value);

                    break;

                case FilterOperator.StartsWith:

                    body = BuildStringMethodCall(
                        property,
                        nameof(string.StartsWith),
                        filter.Value);

                    break;

                case FilterOperator.EndsWith:

                    body = BuildStringMethodCall(
                        property,
                        nameof(string.EndsWith),
                        filter.Value);

                    break;

                default:

                    var convertedValue = ConvertValue(
                        filter.Value,
                        underlyingType);

                    Expression constant = Expression.Constant(
                        convertedValue,
                        underlyingType);

                    if (propertyType != underlyingType)
                    {
                        constant = Expression.Convert(constant,propertyType);
                    }

                    body = filter.Operator switch
                    {
                        FilterOperator.Equals =>
                            Expression.Equal(
                                property,
                                constant),

                        FilterOperator.NotEquals =>
                            Expression.NotEqual(
                                property,
                                constant),

                        FilterOperator.GreaterThan =>
                            Expression.GreaterThan(
                                property,
                                constant),

                        FilterOperator.GreaterThanOrEqual =>
                            Expression.GreaterThanOrEqual(
                                property,
                                constant),

                        FilterOperator.LessThan =>
                            Expression.LessThan(
                                property,
                                constant),

                        FilterOperator.LessThanOrEqual =>
                            Expression.LessThanOrEqual(
                                property,
                                constant),

                        _ => throw new NotSupportedException(
                            $"Filter operator '{filter.Operator}' wordt niet ondersteund.")
                    };

                    break;
            }

            var lambda =
                Expression.Lambda<Func<T, bool>>(
                    body,
                    parameter);

            return query.Where(lambda);
        }

        private static Expression BuildStringMethodCall(
            Expression property,
            string methodName,
            object? value)
        {
            if (property.Type != typeof(string))
            {
                throw new InvalidOperationException(
                    $"Operator '{methodName}' kan alleen worden gebruikt op strings.");
            }

            var stringValue = value?.ToString() ?? string.Empty;

            var method = typeof(string).GetMethod(
                methodName,
                [typeof(string)]);

            if (method is null)
            {
                throw new InvalidOperationException(
                    $"String method '{methodName}' bestaat niet.");
            }

            return Expression.Call(
                property,
                method,
                Expression.Constant(stringValue));
        }

        private static Expression? BuildPropertyExpression(
            Expression parameter,
            string field)
        {
            Expression current = parameter;

            foreach (var part in field.Split('.'))
            {
                var property = current.Type.GetProperty(part);

                if (property is null)
                    return null;

                current = Expression.Property(
                    current,
                    property);
            }

            return current;
        }

        private static object? ConvertValue(
            object? value,
            Type targetType)
        {
            if (value is null)
                return null;

            if (targetType.IsInstanceOfType(value))
                return value;

            if (targetType.IsEnum)
            {
                return Enum.Parse(
                    targetType,
                    value.ToString()!,
                    ignoreCase: true);
            }

            if (targetType == typeof(Guid))
            {
                return Guid.Parse(value.ToString()!);
            }

            if (targetType == typeof(DateTime))
            {
                return DateTime.Parse(value.ToString()!);
            }

            if (targetType == typeof(DateTimeOffset))
            {
                return DateTimeOffset.Parse(
                    value.ToString()!);
            }

            return Convert.ChangeType(
                value,
                targetType);
        }

        private static IQueryable<T> ApplySorting<T>(
            IQueryable<T> query,
            IEnumerable<SortState> sorts)
        {
            var sortList = sorts.ToList();

            if (sortList.Count == 0)
                return query;

            IOrderedQueryable<T>? orderedQuery = null;

            for (var i = 0; i < sortList.Count; i++)
            {
                var sort = sortList[i];

                var parameter =
                    Expression.Parameter(
                        typeof(T),
                        "x");

                var property =
                    BuildPropertyExpression(
                        parameter,
                        sort.Field);

                if (property is null)
                {
                    throw new InvalidOperationException(
                        $"Property '{sort.Field}' bestaat niet op type '{typeof(T).Name}'.");
                }

                var lambda =
                    Expression.Lambda(
                        property,
                        parameter);

                if (i == 0)
                {
                    orderedQuery =
                        sort.Direction ==
                        SortDirection.Ascending
                            ? OrderBy(
                                query,
                                lambda,
                                property.Type)
                            : OrderByDescending(
                                query,
                                lambda,
                                property.Type);
                }
                else
                {
                    orderedQuery =
                        sort.Direction ==
                        SortDirection.Ascending
                            ? ThenBy(
                                orderedQuery!,
                                lambda,
                                property.Type)
                            : ThenByDescending(
                                orderedQuery!,
                                lambda,
                                property.Type);
                }
            }

            return orderedQuery!;
        }

        private static IOrderedQueryable<T> OrderBy<T>(
            IQueryable<T> query,
            LambdaExpression expression,
            Type propertyType)
        {
            return (IOrderedQueryable<T>)
                InvokeQueryableMethod(
                    nameof(Queryable.OrderBy),
                    query,
                    expression,
                    propertyType);
        }

        private static IOrderedQueryable<T> OrderByDescending<T>(
            IQueryable<T> query,
            LambdaExpression expression,
            Type propertyType)
        {
            return (IOrderedQueryable<T>)
                InvokeQueryableMethod(
                    nameof(Queryable.OrderByDescending),
                    query,
                    expression,
                    propertyType);
        }

        private static IOrderedQueryable<T> ThenBy<T>(
            IOrderedQueryable<T> query,
            LambdaExpression expression,
            Type propertyType)
        {
            return (IOrderedQueryable<T>)
                InvokeQueryableMethod(
                    nameof(Queryable.ThenBy),
                    query,
                    expression,
                    propertyType);
        }

        private static IOrderedQueryable<T> ThenByDescending<T>(
            IOrderedQueryable<T> query,
            LambdaExpression expression,
            Type propertyType)
        {
            return (IOrderedQueryable<T>)
                InvokeQueryableMethod(
                    nameof(Queryable.ThenByDescending),
                    query,
                    expression,
                    propertyType);
        }

        private static object InvokeQueryableMethod(
            string methodName,
            IQueryable query,
            LambdaExpression expression,
            Type propertyType)
        {
            var method = typeof(Queryable)
                .GetMethods()
                .Where(x => x.Name == methodName)
                .Where(x => x.IsGenericMethodDefinition)
                .Where(x => x.GetParameters().Length == 2)
                .Single(x =>
                {
                    var parameters = x.GetParameters();

                    return parameters[1]
                        .ParameterType
                        .GetGenericArguments()
                        .Length == 2;
                });

            var genericMethod = method.MakeGenericMethod(
                query.ElementType,
                propertyType);

            return genericMethod.Invoke(
                null,
                [query, expression])!;
        }

        private static IQueryable<T> ApplyPaging<T>(
            IQueryable<T> query,
            int page,
            int pageSize)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 500);

            return query
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }
    }
}

