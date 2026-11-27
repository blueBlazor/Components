using Microsoft.AspNetCore.Components;


namespace GridComponent.Components.Grid
{

    public partial class GridGroupHeader<TItem>
    {
        [CascadingParameter]
        internal Grid<TItem> Grid { get; set; } = default!;

        [Parameter]
        public GridGroup<TItem> Group { get; set; } = default!;
    }

}