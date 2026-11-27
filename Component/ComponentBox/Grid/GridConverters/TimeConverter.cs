using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Helper;
using GridComponent.Components.Grid.Interfaces;
using GridComponent.Components.Grid.Models;

namespace GridComponent.Components.Grid.GridConverters
{
    public class TimeConverter: IGridValueConverter
    {
        public object Convert(object value, GridFieldAttribute metadata, GridContext context)
        {
            if (metadata.Type == GridDataType.Time)
            {
                if (value is not DateTime date)
                    return string.Empty;

                return date.ToString("t", context.Culture);
            }
            else
                return value;
        }
    }
}
