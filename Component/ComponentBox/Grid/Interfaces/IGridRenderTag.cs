using GridComponent.Components.Grid.Context;
using System.Globalization;

namespace GridComponent.Components.Grid.Interfaces
{
    public interface IGridRenderTag
    {
        string Render(object value,GridContext Gridctx);
        
    }
}
