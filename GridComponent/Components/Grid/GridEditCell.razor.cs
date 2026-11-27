
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
namespace GridComponent.Components.Grid
{




    public partial class GridEditCell<TItem>
    {
        [CascadingParameter]
        internal Grid<TItem> Grid { get; set; } = default!;

        [Parameter]
        public TItem Item { get; set; } = default!;

        [Parameter]
        public GridColumn<TItem> Column { get; set; } = default!;

        private string? CurrentValue =>
            Column.GetValue(Item)?.ToString();

        private async Task ValueChanged(
            ChangeEventArgs args)
        {
            Column.SetValue(
                Item,
                args.Value);

            await Grid.EndEdit();
        }

        private async Task KeyDown(
            KeyboardEventArgs args)
        {
            if (args.Key == "Enter" ||
                args.Key == "Escape")
            {
                await Grid.EndEdit();
            }
        }
    }
}