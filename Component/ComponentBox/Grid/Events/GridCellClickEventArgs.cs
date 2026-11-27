namespace GridComponent.Components.Grid.Events
{
    public class GridCellClickEventArgs<TItem>
    {
        public TItem Item { get; init; } = default!;

        public GridColumn<TItem> Column { get; init; }
            = default!;
    }
}
