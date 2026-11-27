using Microsoft.AspNetCore.Components;
namespace GridComponent.Components.Grid
{

    public partial class GridCell<TItem>
    {
        [CascadingParameter]
        internal Grid<TItem> ParentGrid { get; set; } = default!;

        [Parameter]
        public TItem Item { get; set; } = default!;

        [Parameter]
        public GridColumn<TItem> Column { get; set; } = default!;

        private async Task Click()
        {
            await ParentGrid.HandleCellClick(Item, Column);
        }

        private string RenderValue()
        {
            // Eerst de originele waarde uit het object halen
            object? value = Column.GetValue(Item);

            // Null gewoon leeg tonen
            if (value is null)
                return string.Empty;


            // Heeft de property een GridFieldAttribute?
            if (Column.Metadata is not null)
            {
                // 1. Converter ophalen
                var converter = ParentGrid.ValueConverterFactory.Get( Column.Metadata.Type);

                // 2. Waarde converteren
                var convertedValue = converter.Convert( value, Column.Metadata,ParentGrid.Context);

                // 3. Renderer ophalen
                var renderer =ParentGrid.RenderFactory.Get( Column.Metadata.Type);

                // 4. Waarde renderen
                return renderer.Render( convertedValue, ParentGrid.Context);
            }


            // Geen GridFieldAttribute:
            // gewoon de originele waarde tonen
            return value.ToString() ?? string.Empty;
        }
    }
}