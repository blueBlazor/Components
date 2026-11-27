using Microsoft.AspNetCore.Components;

namespace GridComponent.Components.Grid
{

    public partial class GridHeader<TItem>
    {
        [CascadingParameter]
        internal Grid<TItem> ParentGrid { get; set; } = default!;

        private async Task Click(
            GridColumn<TItem> column)
        {
            await ParentGrid.HandleColumnHeaderClick(column);
        }

        private void StartDrag(GridColumn<TItem> column)
        {
            DraggedColumn = column;
        }

        internal static GridColumn<TItem>? DraggedColumn { get; private set; }
    }
}