using GridComponent.Components.RecipeGrid.Helper;

namespace GridComponent.Components.RecipeGrid.Interfaces
{
    public interface IRecipeValueConverter
    {
        object Convert(object value, RecipeFieldAttribute metadata, RecipeContext context);
    }
}
