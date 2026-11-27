using Microsoft.AspNetCore.Components;

namespace GridComponent.Components.Grid.Interfaces
{
    public interface IGridRender
    {
        Type ComponentType { get; }

        IDictionary<string, object?> GetParameters<TItem>(object? value,GridColumn<TItem> column);
    }
}
