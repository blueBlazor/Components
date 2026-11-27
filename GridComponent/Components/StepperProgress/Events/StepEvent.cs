using Microsoft.AspNetCore.Components.Web;

namespace GridComponent.Components.StepperProgress.Events
{
    public class StepEvent<TStep>:EventArgs 
    {
        public StepperStep<TStep> Step { get; set; }
        public MouseEventArgs Mouse { get; set; }
    }
}
