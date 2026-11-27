using Microsoft.AspNetCore.Components;

namespace GridComponent.Components.Grid
{
    public partial class GridGroupPanel<TItem>
    {
        [CascadingParameter]
        internal Grid<TItem> Grid { get; set; } = default!;

        private async Task Drop()
        {
            var column =
                GridHeader<TItem>.DraggedColumn;

            if (column == null)
                return;

            await Grid.AddGroup(column);
        }

        private async Task Remove(
            string field)
        {
            await Grid.RemoveGroup(field);
        }
    }
}