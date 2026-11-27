namespace GridComponent.Components.Grid.Events
{
    public class GridGroupChangedEventArgs
    {
        public string Field { get; init; } = string.Empty;

        public bool Added { get; init; }
    }
}
