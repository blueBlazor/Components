using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Helper;
using GridComponent.Components.Grid.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GridComponent.Components.Grid.GridConverters
{
    public class TextConverter : IGridValueConverter
    {
        public object Convert(object value, GridFieldAttribute metadata, GridContext context)
        {
            //Translations hier zetten ????
            return value.ToString();
        }
    }
}
