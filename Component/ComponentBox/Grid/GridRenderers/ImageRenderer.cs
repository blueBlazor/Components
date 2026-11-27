using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Interfaces;

namespace GridComponent.Components.Grid.GridRenderers
{
    public class ImageRenderer : IGridRenderTag
    {
        public string Render(object value,GridContext GridCtx)
        {
            return
            $"<img src='{value}' />";
        }
    }
}
