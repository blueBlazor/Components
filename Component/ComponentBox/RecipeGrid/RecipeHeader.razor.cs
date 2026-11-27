using Microsoft.AspNetCore.Components;

namespace GridComponent.Components.RecipeGrid
{
    public partial class RecipeHeader<TIngredient>
    {
        [CascadingParameter]
        public RecipeGrid<TIngredient> ParentRecipe { get; set; }

    }
}