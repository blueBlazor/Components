using GridComponent.Components.RecipeGrid.Entities;
using GridComponent.Components.RecipeGrid.Models;
using Microsoft.AspNetCore.Components;

namespace GridComponent.Components.Pages
{
    public partial class RecipePage:ComponentBase
    {
      
        private Recipe? Pancakes { get; set; }
        protected override async Task OnParametersSetAsync()
        {
            await Task.Delay(5000);
            Pancakes = new Recipe
            {
                RecipeId = 1,
                RecipeName = "Pancakes",
                RecipeBatchNr = 1,

                UnitSystem = UnitSystem.Metric,

                TotalAmount = 1000m,

                Ingredients = new List<Ingredient>
                {
                    new()
                    {
                        IngredientId = 1,
                        Name = "Flour",
                        Description = "Wheat flour",
                        SetpointAmount = 500m,
                        Unit = IngredientUnit.Gram,
                        Status = IngredientStatus.Pending,

                        Allergies = new List<Allergie>
                        {
                            new()
                            {
                                Id = 1,
                                Name = "Gluten",
                                Description = "Contains gluten",
                                Icon = "gluten.svg",
                                Containing = true
                            }
                        }
                    },

                    new()
                    {
                        IngredientId = 2,
                        Name = "Milk",
                        Description = "Whole milk",
                        SetpointAmount = 400m,
                        Unit = IngredientUnit.Milliliter,
                        Status = IngredientStatus.Pending,

                        Allergies = new List<Allergie>
                        {
                            new()
                            {
                                Id = 2,
                                Name = "Milk",
                                Description = "Contains milk",
                                Icon = "milk.svg",
                                Containing = true
                            }
                        }
                    },

                    new()
                    {
                        IngredientId = 3,
                        Name = "Eggs",
                        Description = "Chicken eggs",
                        SetpointAmount = 3m,
                        Unit = IngredientUnit.Piece,
                        Status = IngredientStatus.Pending,

                        Allergies = new List<Allergie>
                        {
                            new()
                            {
                                Id = 3,
                                Name = "Egg",
                                Description = "Contains egg",
                                Icon = "egg.svg",
                                Containing = true
                            }
                        }
                    },

                    new()
                    {
                        IngredientId = 4,
                        Name = "Sugar",
                        Description = "Granulated sugar",
                        SetpointAmount = 50m,
                        Unit = IngredientUnit.Gram,
                        Status = IngredientStatus.Pending,

                        Allergies = new List<Allergie>()
                    },

                    new()
                    {
                        IngredientId = 5,
                        Name = "Salt",
                        Description = "Table salt",
                        SetpointAmount = 2m,
                        Unit = IngredientUnit.Gram,
                        Status = IngredientStatus.Pending,

                        Allergies = new List<Allergie>()
                    }
                }
            };
        }

      
    }

    
}