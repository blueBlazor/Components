using GridComponent.Components.Grid.States;

namespace GridComponent.Components.Grid.Events
{
    public class GridFilterChangedEventArgs
    {
        public string Field { get; init; } = string.Empty;

        public FilterOperator Operator { get; init; }

        public string? Value { get; init; }
    }
}
