using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Interfaces;

namespace GridComponent.Components.Grid.GridRenderers
{
    public class EmailRenderer : IGridRenderTag
    {
        public string Render(object value,GridContext GridCtx)
        {
            var email = value.ToString();

            return $"<a href='mailto:{email}'>{email}</a>";
        }
    }
}
