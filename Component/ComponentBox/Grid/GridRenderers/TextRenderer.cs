using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Interfaces;

namespace GridComponent.Components.Grid.GridRenderers
{
    public class TextRenderer: IGridRenderTag
    {
        public string Render(object value, GridContext GridCtx)
        {
            //// TRANSLATIONS !!!!!????? met language classrepository
            return value.ToString();

        }
    }
}
