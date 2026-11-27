using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Helper;

namespace GridComponent.Components.Grid.Interfaces
{
    public interface IGridValueConverter
    {
        object Convert(object value, GridFieldAttribute metadata, GridContext context);
    }
}
