namespace GridComponent.Components.Grid.States
{

    public enum FilterOperator
    {
        Contains,
        StartsWith,
        EndsWith,
        Equals,
        NotEquals,
        GreaterThan,
        GreaterThanOrEqual,
        LessThan,
        LessThanOrEqual,
        IsNull,
        IsNotNull
    }

    public class FilterState
    {
        public string Field { get; set; } = string.Empty;

        public FilterOperator Operator { get; set; }
            = FilterOperator.Contains;

        public string? Value { get; set; }
    }
}
