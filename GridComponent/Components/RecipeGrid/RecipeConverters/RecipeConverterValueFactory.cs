
using GridComponent.Components.RecipeGrid.Interfaces;
using GridComponent.Components.RecipeGrid.Models;

namespace GridComponent.Components.RecipeGrid.RecipeConverters
{
    public class RecipeConverterValueFactory
    {
        private readonly Dictionary<RecipeDatatype, IRecipeValueConverter> converters =
           new()
           {
            { RecipeDatatype.Temperature, new TemperatureConverter() },
            { RecipeDatatype.Weight, new WeightConverter() },
            { RecipeDatatype.Amount, new AmountConverter() }
           };

        public IRecipeValueConverter Get(RecipeDatatype type)
        {
            return converters[type];
        }
    }
}
