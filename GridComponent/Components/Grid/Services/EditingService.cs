using GridComponent.Components.Grid.States;

namespace GridComponent.Components.Grid.Services
{

    public class GridEditingService<TItem>
    {
        public void BeginEdit(
            GridState<TItem> state,
            TItem item,
            string field)
        {
            state.EditingItem = item;
            state.EditingField = field;
        }

        public void EndEdit(
            GridState<TItem> state)
        {
            state.EditingItem = default;
            state.EditingField = null;
        }

        public bool IsEditing(
            GridState<TItem> state,
            TItem item,
            string field)
        {
            return EqualityComparer<TItem>.Default.Equals(
                       state.EditingItem,
                       item)
                   && state.EditingField == field;
        }
    }
}
