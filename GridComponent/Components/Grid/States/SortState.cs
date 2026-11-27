namespace GridComponent.Components.Grid.States
{
    public enum SortDirection
    {
        None,
        Ascending,
        Descending
    }

    public class SortState
    {
        public string Field { get; set; } = string.Empty;

        public SortDirection Direction { get; set; }
    }
}
