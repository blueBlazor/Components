namespace GridComponent.Components.StepperProgress.Entities
{
    public class ProductionStep
    {
        public string Name { get; set; } = string.Empty;

        public decimal CurrentValue { get; set; }

        public decimal GoalValue { get; set; }

        public string Unit { get; set; } = string.Empty;

        public string Icon { get; set; } = string.Empty;

        public string BackgroundColor { get; set; } = "#447722";

        public bool IsActive { get; set; }

        public bool IsCompleted { get; set; }

        public bool IsLast { get; set; }
    }
}
