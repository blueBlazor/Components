using GridComponent.Components.RecipeGrid.Entities;
using Microsoft.AspNetCore.Components;

namespace GridComponent.Components.RecipeGrid
{

    public partial class RecipeRow<TIngredient>
    {
        [CascadingParameter]
        public RecipeGrid<TIngredient> ParentRecipe { get; set; } = default!;
        [Parameter]
        public double ProgressPercentage { get; set; }
        [Parameter]
        public TIngredient IngredientItem { get; set; }


        private string GetDescription(TIngredient ingredient)
        {
            var property = typeof(TIngredient)
                .GetProperty("Description");

            return property?.GetValue(ingredient)?.ToString()
                ?? "";
        }


        private List<Allergie> GetAllergies(TIngredient ingredient)
        {
            var property = typeof(TIngredient)
                .GetProperty("Allergies");

            return property?.GetValue(ingredient) as List<Allergie> ?? new List<Allergie>();
        }
    }
}