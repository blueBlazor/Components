namespace GridComponent.Components.Grid.Services
{
    using GridComponent.Components.Grid.States;


    public class GridGroupingService<TItem>
    {
        public void AddGroup(
            GridState<TItem> state,
            string field)
        {
            if (state.Groups.Any(x => x.Field == field))
                return;

            state.Groups.Add(new GroupState
            {
                Field = field,
                Order = state.Groups.Count
            });
        }

        public void RemoveGroup(
            GridState<TItem> state,
            string field)
        {
            var group =
                state.Groups.FirstOrDefault(x => x.Field == field);

            if (group == null)
                return;

            state.Groups.Remove(group);

            Reorder(state);
        }

        private static void Reorder(
            GridState<TItem> state)
        {
            for (var i = 0; i < state.Groups.Count; i++)
            {
                state.Groups[i].Order = i;
            }
        }

        public IEnumerable<IGrouping<object?, TItem>> Group(
            IEnumerable<TItem> source,
            string field)
        {
            var property =
                typeof(TItem).GetProperty(field);

            if (property == null)
                return Enumerable.Empty<IGrouping<object?, TItem>>();

            return source.GroupBy(
                item => property.GetValue(item));
        }
    }
}
