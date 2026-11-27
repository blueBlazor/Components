using GridComponent.Components.RecipeGrid;
using GridComponent.Components.RecipeGrid.Entities;

namespace GridComponent.Components.StepperProgress.State
{
    public class StepperState<TStep>
    {
        public List<StepperStep<TStep>> Steps { get; } = [];
        public int ActiveStep {  get; set; }

        public decimal TotalActualPercentage { get; set; }
        public decimal TotalGoalPercentage { get; set; }
    }
}
