using GridComponent.Components.Grid.Context;
using GridComponent.Components.Grid.Events;
using GridComponent.Components.Grid.GridConverters;
using GridComponent.Components.Grid.GridRenderers;
using GridComponent.Components.Grid.Services;
using GridComponent.Components.Grid.States;
using Microsoft.AspNetCore.Components;
using System.Globalization;

namespace GridComponent.Components.Grid
{
    public partial class Grid<TItem> : ComponentBase
    {
        [CascadingParameter]
        public CultureInfo Culture { get; set; }

        [Parameter]
        public IEnumerable<TItem> Data { get; set; } = Enumerable.Empty<TItem>();

        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        [Parameter]
        public bool ShowFilterRow { get; set; }

        [Parameter]
        public bool ShowGroupPanel { get; set; }

        [Parameter]
        public bool EnableVirtualization { get; set; }

        [Parameter]
        public bool MultiSort { get; set; }

        [Parameter]
        public EventCallback<GridRowClickEventArgs<TItem>> OnRowClick { get; set; }

        [Parameter]
        public EventCallback<GridCellClickEventArgs<TItem>> OnCellClick { get; set; }

        [Parameter]
        public EventCallback<GridColumnHeaderClickEventArgs<TItem>> OnColumnHeaderClick { get; set; }

        [Parameter]
        public EventCallback<GridFilterChangedEventArgs> OnFilterChanged { get; set; }

        [Parameter]
        public EventCallback<GridGroupChangedEventArgs> OnGroupChanged { get; set; }

        [Parameter]
        public EventCallback OnExcelExportClick { get; set; }

        [Parameter]
        public EventCallback OnPdfExportClick { get; set; }

        internal GridState<TItem> State { get; } = new();

        internal GridSortingService<TItem> SortingService { get; } = new();

        internal GridFilteringService<TItem> FilteringService { get; } = new();

        internal GridGroupingService<TItem> GroupingService { get; } = new();

        internal GridEditingService<TItem> EditingService { get; } = new();

        internal List<GridColumn<TItem>> Columns => State.Columns;
        public GridContext Context { get; set; } = new();
        public GridRenderFactory RenderFactory { get; set; } = new();

        public GridValueConverterFactory ValueConverterFactory { get; set; } = new();

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            Context.Culture = Culture;
        }

        internal IEnumerable<TItem> VisibleData
        {
            get
            {
                IEnumerable<TItem> result = Data;

                result = FilteringService.Apply(result, State.Filters);
                result = SortingService.Apply(result, State.Sorts);

                return result;
            }
        }


        internal IEnumerable<GridGroup<TItem>> GroupedData
        {
            get
            {
                var data = VisibleData;

                if (!State.Groups.Any())
                    return [];

                return BuildGroups(data, 0);
            }
        }


        internal void RegisterColumn(GridColumn<TItem> column)
        {
            if (Columns.Contains(column))
                return;

            Columns.Add(column);
        }


        internal async Task HandleRowClick(TItem item)
        {
            State.SelectedItems.Clear();
            State.SelectedItems.Add(item);

            await OnRowClick.InvokeAsync(
                new GridRowClickEventArgs<TItem>
                {
                    Item = item
                });

            StateHasChanged();
        }


        internal async Task HandleCellClick(TItem item, GridColumn<TItem> column)
        {
            await OnCellClick.InvokeAsync(
                new GridCellClickEventArgs<TItem>
                {
                    Item = item,
                    Column = column
                });
        }


        internal async Task HandleColumnHeaderClick(GridColumn<TItem> column)
        {
            await OnColumnHeaderClick.InvokeAsync(
                new GridColumnHeaderClickEventArgs<TItem>
                {
                    Column = column
                });

            if (!column.Metadata.Sortable)
                return;

            SortingService.ToggleSort(State, column.PropertyName, MultiSort);

            StateHasChanged();
        }


        internal async Task SetFilter(GridColumn<TItem> column, FilterOperator op, string? value)
        {
            FilteringService.SetFilter(State, column.PropertyName, op, value);

            await OnFilterChanged.InvokeAsync(
                new GridFilterChangedEventArgs
                {
                    Field = column.PropertyName,
                    Operator = op,
                    Value = value
                });

            StateHasChanged();
        }


        internal async Task AddGroup(GridColumn<TItem> column)
        {
            if (!column.Metadata.Groupable)
                return;

            GroupingService.AddGroup(
                State,
                column.PropertyName);

            await OnGroupChanged.InvokeAsync(
                new GridGroupChangedEventArgs
                {
                    Field = column.PropertyName,
                    Added = true
                });

            StateHasChanged();
        }


        internal async Task RemoveGroup(string field)
        {
            GroupingService.RemoveGroup(State, field);

            await OnGroupChanged.InvokeAsync(
                new GridGroupChangedEventArgs
                {
                    Field = field,
                    Added = false
                });

            StateHasChanged();
        }


        internal async Task BeginEdit(
            TItem item,
            GridColumn<TItem> column)
        {
            if (!column.Editable)
                return;

            EditingService.BeginEdit(
                State,
                item,
                column.PropertyName);

            await InvokeAsync(StateHasChanged);
        }


        internal async Task EndEdit()
        {
            EditingService.EndEdit(State);

            await InvokeAsync(StateHasChanged);
        }


        private IEnumerable<GridGroup<TItem>> BuildGroups(
            IEnumerable<TItem> source,
            int level)
        {
            if (level >= State.Groups.Count)
                return [];

            var field = State.Groups[level].Field;

            var property = typeof(TItem).GetProperty(field);

            if (property == null)
                return [];

            var groups = source
                .GroupBy(x => property.GetValue(x))
                .Select(group =>
                {
                    var result = new GridGroup<TItem>
                    {
                        Field = field,
                        Key = group.Key
                    };

                    if (level + 1 < State.Groups.Count)
                    {
                        result.Children =
                            BuildGroups(group, level + 1);
                    }
                    else
                    {
                        result.Items = group;
                    }

                    return result;
                });

            return groups;
        }
    }

    public sealed class GridGroup<TItem>
    {
        public string Field { get; set; } = string.Empty;

        public object? Key { get; set; }

        public IEnumerable<TItem> Items { get; set; } = Enumerable.Empty<TItem>();

        public IEnumerable<GridGroup<TItem>> Children { get; set; } = Enumerable.Empty<GridGroup<TItem>>();
    }

}

