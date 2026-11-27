namespace GridComponent.Components.Grid.Events
{
    public class GridRowClickEventArgs<TItem>
    {
        public TItem Item { get; init; } = default!;
    }
}
