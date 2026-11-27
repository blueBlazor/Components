namespace GridComponent.Components.Grid.States
{
    public class GridState<TItem>
    {
        public List<GridColumn<TItem>> Columns { get; } = [];

        public List<SortState> Sorts { get; } = [];

        public List<FilterState> Filters { get; } = [];

        public List<GroupState> Groups { get; } = [];

        public HashSet<TItem> SelectedItems { get; } = [];

        public TItem? EditingItem { get; set; }

        public string? EditingField { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 50;


        public GridRequest CreateRequest()
        {
            return new GridRequest
            {
                Filters = [.. Filters],
                Sorts = [.. Sorts],
                Groups = [.. Groups],
                Page = Page,
                PageSize = PageSize
            };
        }
    }
}
