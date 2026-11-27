namespace GridComponent.Components.Grid.Services
{
    using GridComponent.Components.Grid.States;


    public class GridFilteringService<TItem>
    {
        public IEnumerable<TItem> Apply(IEnumerable<TItem> source, IReadOnlyList<FilterState> filters)
        {
            foreach (var filter in filters)
            {
                if (string.IsNullOrWhiteSpace(filter.Value))
                    continue;

                source = source.Where(item =>
                    Matches(item, filter));
            }

            return source;
        }

        private static bool Matches( TItem item, FilterState filter)
        {
            var property =
                typeof(TItem).GetProperty(filter.Field);

            if (property == null)
                return true;

            var value =
                property.GetValue(item)?.ToString();

            if (value == null)
                return false;

            var filterValue = filter.Value ?? string.Empty;

            return filter.Operator switch
            {
                FilterOperator.Contains =>
                    value.Contains(filterValue,StringComparison.OrdinalIgnoreCase),

                FilterOperator.StartsWith =>
                    value.StartsWith( filterValue, StringComparison.OrdinalIgnoreCase),

                FilterOperator.EndsWith =>
                    value.EndsWith(filterValue, StringComparison.OrdinalIgnoreCase),

                FilterOperator.Equals =>
                    string.Equals( value, filterValue,StringComparison.OrdinalIgnoreCase),

                FilterOperator.NotEquals =>
                    !string.Equals(value,filterValue,StringComparison.OrdinalIgnoreCase),

                FilterOperator.GreaterThan =>
                    Compare(value, filterValue) > 0,

                FilterOperator.GreaterThanOrEqual =>
                    Compare(value, filterValue) >= 0,

                FilterOperator.LessThan =>
                    Compare(value, filterValue) < 0,

                FilterOperator.LessThanOrEqual =>
                    Compare(value, filterValue) <= 0,

                _ => true
            };
        }

        private static int Compare( string left, string right)
        {
            if (decimal.TryParse(left, out var leftNumber) &&
                decimal.TryParse(right, out var rightNumber))
            {
                return leftNumber.CompareTo(rightNumber);
            }

            return string.Compare(
                left,
                right,
                StringComparison.OrdinalIgnoreCase);
        }

        public void SetFilter( GridState<TItem> state, string field,FilterOperator op,string? value)
        {
            var existing = state.Filters.FirstOrDefault(x => x.Field == field);

            if (existing == null)
            {
                existing = new FilterState
                {
                    Field = field
                };

                state.Filters.Add(existing);
            }

            existing.Operator = op;
            existing.Value = value;
        }
    }
}
