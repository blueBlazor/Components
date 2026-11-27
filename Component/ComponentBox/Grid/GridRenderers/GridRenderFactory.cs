using GridComponent.Components.Grid.Interfaces;
using GridComponent.Components.Grid.Models;

namespace GridComponent.Components.Grid.GridRenderers
{
    public class GridRenderFactory
    {

        private readonly Dictionary<GridDataType, IGridRenderTag> renderers =
        new()
        {
        {GridDataType.Email,new EmailRenderer()},
        {GridDataType.Text, new TextRenderer()},
        {GridDataType.Image,new ImageRenderer()},
        {GridDataType.Currency,new CurrencyRenderer()}
        };


        public IGridRenderTag Get(GridDataType type)
        {
            return renderers[type];
        }
    }
}
