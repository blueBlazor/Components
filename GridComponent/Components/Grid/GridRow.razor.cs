namespace GridComponent.Components.Grid
{
    using Microsoft.AspNetCore.Components;


    public partial class GridRow<TItem>
    {
        [CascadingParameter]
        internal Grid<TItem> Grid { get; set; } = default!;

        [Parameter]
        public TItem Item { get; set; } = default!;

        private async Task Click()
        {
            await Grid.HandleRowClick(Item);
        }
    }
}