using GridComponent.Components.Grid.States;

namespace GridComponent.Components.Grid.Services
{
    public class GridSortingService<TItem>
    {
        public IEnumerable<TItem> Apply(
            IEnumerable<TItem> source,
            IReadOnlyList<SortState> sorts)
        {
            if (!sorts.Any())
                return source;

            IOrderedEnumerable<TItem>? ordered = null;

            foreach (var sort in sorts)
            {
                var property =
                    typeof(TItem).GetProperty(sort.Field);

                if (property == null)
                    continue;

                Func<TItem, object?> selector =
                    item => property.GetValue(item);

                if (ordered == null)
                {
                    ordered = sort.Direction == SortDirection.Ascending
                        ? source.OrderBy(selector)
                        : source.OrderByDescending(selector);
                }
                else
                {
                    ordered = sort.Direction == SortDirection.Ascending
                        ? ordered.ThenBy(selector)
                        : ordered.ThenByDescending(selector);
                }
            }

            return ordered ?? source;
        }

        public void ToggleSort(GridState<TItem> state,string field, bool multiSort)
        {
            var existing = state.Sorts.FirstOrDefault(x => x.Field == field);

            if (!multiSort)
                state.Sorts.Clear();

            if (existing == null)
            {
                state.Sorts.Add(new SortState
                {
                    Field = field,
                    Direction = SortDirection.Ascending
                });

                return;
            }

            if (existing.Direction == SortDirection.Ascending)
            {
                existing.Direction = SortDirection.Descending;
                return;
            }

            state.Sorts.Remove(existing);
        }
    }
}
