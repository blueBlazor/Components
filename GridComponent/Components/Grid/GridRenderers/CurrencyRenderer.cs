using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Interfaces;
using System.Globalization;

namespace GridComponent.Components.Grid.GridRenderers
{
    public class CurrencyRenderer : IGridRenderTag
    {
        public string Render(object value,GridContext GridCtx)
        {
             return value.ToString();

        }
    }
}
