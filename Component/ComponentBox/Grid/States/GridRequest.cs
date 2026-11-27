namespace GridComponent.Components.Grid.States
{
    public sealed class GridRequest
    {
        public List<FilterState> Filters { get; init; } = [];

        public List<SortState> Sorts { get; init; } = [];

        public List<GroupState> Groups { get; init; } = [];

        public int Page { get; init; }

        public int PageSize { get; init; }
    }
}
