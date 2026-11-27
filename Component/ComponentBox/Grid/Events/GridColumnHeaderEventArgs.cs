namespace GridComponent.Components.Grid.Events
{
    public class GridColumnHeaderClickEventArgs<TItem>
    {
        public GridColumn<TItem> Column { get; init; }
            = default!;
    }
}
