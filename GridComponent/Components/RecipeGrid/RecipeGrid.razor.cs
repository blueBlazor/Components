using GridComponent.Components.RecipeGrid.States;
using Microsoft.AspNetCore.Components;
using System.Globalization;

namespace GridComponent.Components.RecipeGrid
{
    public partial class RecipeGrid<TIngredient>
    {
        [CascadingParameter]
        public CultureInfo Culture { get; set; } = CultureInfo.InvariantCulture;

        [Parameter]
        public IEnumerable<TIngredient> Data { get; set; }
            = Enumerable.Empty<TIngredient>();

        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        [Parameter]
        public Func<TIngredient, double>? Progress { get; set; }
        internal RecipeState<TIngredient> State { get; } = new();

        internal List<RecipeColumn<TIngredient>> Columns
            => State.Columns;


        private double GetProgress(TIngredient ingredient)
        {
            if (Progress is null)
                return 0;

            return Math.Clamp(Progress(ingredient), 0, 100);
        }
        internal void RegisterColumn(RecipeColumn<TIngredient> column)
        {
            if (Columns.Contains(column))
                return;

            Columns.Add(column);

            InvokeAsync(StateHasChanged);
        }


        internal async Task BeginEdit(
            TIngredient item,
            RecipeColumn<TIngredient> column)
        {
            State.EditingItem = item;
            State.EditingField = column.Field.Name;

            await InvokeAsync(StateHasChanged);
        }


        internal async Task EndEdit()
        {
            State.EditingItem = default;
            State.EditingField = null;

            await InvokeAsync(StateHasChanged);
        }
    }
}