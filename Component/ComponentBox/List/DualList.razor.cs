


using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

public partial class DualList<TItem>
{
    // ============================================================
    // DATA
    // ============================================================

    [Parameter]
    public IEnumerable<TItem> LeftItems { get; set; } = [];

    [Parameter]
    public EventCallback<IEnumerable<TItem>> LeftItemsChanged { get; set; }


    [Parameter]
    public IEnumerable<TItem> RightItems { get; set; } = [];

    [Parameter]
    public EventCallback<IEnumerable<TItem>> RightItemsChanged { get; set; }


    // ============================================================
    // ITEM DISPLAY
    // ============================================================

    /// <summary>
    /// Determines which text is displayed for an item.
    /// </summary>
    [Parameter, EditorRequired]
    public Func<TItem, string> ItemText { get; set; } = default!;


    // ============================================================
    // OPTIONS
    // ============================================================

    /// <summary>
    /// Enables the up/down buttons.
    /// </summary>
    [Parameter]
    public bool IsOrdered { get; set; }


    // ============================================================
    // SELECTION
    // ============================================================

    private readonly List<TItem> SelectedLeftItems = [];

    private readonly List<TItem> SelectedRightItems = [];


    // ============================================================
    // DRAG STATE
    // ============================================================

    private int? DraggedIndex { get; set; }

    private bool DraggedFromLeft { get; set; }


    // ============================================================
    // BUTTON STATE
    // ============================================================

    private bool CanMoveLeft =>
        SelectedRightItems.Count > 0;


    private bool CanMoveRight =>
        SelectedLeftItems.Count > 0;


    private bool CanMoveUp
    {
        get
        {
            if (!IsOrdered)
                return false;

            if (SelectedLeftItems.Count > 0)
            {
                var items = LeftItems.ToList();

                foreach (var item in SelectedLeftItems)
                {
                    var index = items.IndexOf(item);

                    if (index > 0)
                        return true;
                }
            }

            if (SelectedRightItems.Count > 0)
            {
                var items = RightItems.ToList();

                foreach (var item in SelectedRightItems)
                {
                    var index = items.IndexOf(item);

                    if (index > 0)
                        return true;
                }
            }

            return false;
        }
    }


    private bool CanMoveDown
    {
        get
        {
            if (!IsOrdered)
                return false;

            if (SelectedLeftItems.Count > 0)
            {
                var items = LeftItems.ToList();

                foreach (var item in SelectedLeftItems)
                {
                    var index = items.IndexOf(item);

                    if (index >= 0 && index < items.Count - 1)
                        return true;
                }
            }

            if (SelectedRightItems.Count > 0)
            {
                var items = RightItems.ToList();

                foreach (var item in SelectedRightItems)
                {
                    var index = items.IndexOf(item);

                    if (index >= 0 && index < items.Count - 1)
                        return true;
                }
            }

            return false;
        }
    }


    // ============================================================
    // LEFT ITEM CLICK
    // ============================================================

    private void OnLeftItemClick(
        int index,
        MouseEventArgs e)
    {
        var items = LeftItems.ToList();

        if (index < 0 || index >= items.Count)
            return;

        var item = items[index];

        SelectItem(
            item,
            SelectedLeftItems,
            SelectedRightItems,
            e);
    }


    // ============================================================
    // RIGHT ITEM CLICK
    // ============================================================

    private void OnRightItemClick(
        int index,
        MouseEventArgs e)
    {
        var items = RightItems.ToList();

        if (index < 0 || index >= items.Count)
            return;

        var item = items[index];

        SelectItem(
            item,
            SelectedRightItems,
            SelectedLeftItems,
            e);
    }


    // ============================================================
    // SELECT ITEM
    // ============================================================

    private void SelectItem(
        TItem item,
        System.Collections.Generic.List<TItem> selectedItems,
        System.Collections.Generic.List<TItem> otherSelectedItems,
        MouseEventArgs e)
    {
        // Ctrl / Cmd = toggle selection
        if (e.CtrlKey || e.MetaKey)
        {
            if (selectedItems.Contains(item))
            {
                selectedItems.Remove(item);
            }
            else
            {
                selectedItems.Add(item);
            }

            return;
        }

        // Normal click = clear previous selection
        selectedItems.Clear();
        otherSelectedItems.Clear();

        selectedItems.Add(item);
    }


    // ============================================================
    // SELECTION HELPERS
    // ============================================================

    private bool IsLeftSelected(TItem item)
    {
        return SelectedLeftItems.Contains(item);
    }


    private bool IsRightSelected(TItem item)
    {
        return SelectedRightItems.Contains(item);
    }


    // ============================================================
    // MOVE RIGHT
    // ============================================================

    private async Task MoveRight()
    {
        if (SelectedLeftItems.Count == 0)
            return;

        var left = LeftItems.ToList();
        var right = RightItems.ToList();

        var itemsToMove = SelectedLeftItems.ToList();

        foreach (var item in itemsToMove)
        {
            left.Remove(item);
            right.Add(item);
        }

        LeftItems = left;
        RightItems = right;

        SelectedLeftItems.Clear();
        SelectedRightItems.Clear();

        SelectedRightItems.AddRange(itemsToMove);

        await NotifyChanges();
    }


    // ============================================================
    // MOVE LEFT
    // ============================================================

    private async Task MoveLeft()
    {
        if (SelectedRightItems.Count == 0)
            return;

        var left = LeftItems.ToList();
        var right = RightItems.ToList();

        var itemsToMove = SelectedRightItems.ToList();

        foreach (var item in itemsToMove)
        {
            right.Remove(item);
            left.Add(item);
        }

        LeftItems = left;
        RightItems = right;

        SelectedLeftItems.Clear();
        SelectedRightItems.Clear();

        SelectedLeftItems.AddRange(itemsToMove);

        await NotifyChanges();
    }


    // ============================================================
    // MOVE UP
    // ============================================================

    private async Task MoveUp()
    {
        if (!IsOrdered)
            return;


        // LEFT
        if (SelectedLeftItems.Count > 0)
        {
            var left = MoveItemsUp(
                LeftItems.ToList(),
                SelectedLeftItems);

            LeftItems = left;

            await LeftItemsChanged.InvokeAsync(LeftItems);

            return;
        }


        // RIGHT
        if (SelectedRightItems.Count > 0)
        {
            var right = MoveItemsUp(
                RightItems.ToList(),
                SelectedRightItems);

            RightItems = right;

            await RightItemsChanged.InvokeAsync(RightItems);
        }
    }


    // ============================================================
    // MOVE DOWN
    // ============================================================

    private async Task MoveDown()
    {
        if (!IsOrdered)
            return;


        // LEFT
        if (SelectedLeftItems.Count > 0)
        {
            var left = MoveItemsDown(
                LeftItems.ToList(),
                SelectedLeftItems);

            LeftItems = left;

            await LeftItemsChanged.InvokeAsync(LeftItems);

            return;
        }


        // RIGHT
        if (SelectedRightItems.Count > 0)
        {
            var right = MoveItemsDown(
                RightItems.ToList(),
                SelectedRightItems);

            RightItems = right;

            await RightItemsChanged.InvokeAsync(RightItems);
        }
    }


    // ============================================================
    // MOVE ITEMS UP
    // ============================================================

    private List<TItem> MoveItemsUp(
        List<TItem> items,
        List<TItem> selectedItems)
    {
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];

            if (!selectedItems.Contains(item))
                continue;

            if (i == 0)
                continue;

            var previousItem = items[i - 1];

            // Als het vorige item ook geselecteerd is,
            // hoeft dit item niet apart verplaatst te worden.
            if (selectedItems.Contains(previousItem))
                continue;

            items[i - 1] = item;
            items[i] = previousItem;
        }

        return items;
    }


    // ============================================================
    // MOVE ITEMS DOWN
    // ============================================================

    private List<TItem> MoveItemsDown(
     List<TItem> items,
     List<TItem> selectedItems)
    {
        for (var i = items.Count - 1; i >= 0; i--)
        {
            var item = items[i];

            if (!selectedItems.Contains(item))
                continue;

            if (i >= items.Count - 1)
                continue;

            var nextItem = items[i + 1];

            // Als het volgende item ook geselecteerd is,
            // hoeft dit item niet apart verplaatst te worden.
            if (selectedItems.Contains(nextItem))
                continue;

            items[i + 1] = item;
            items[i] = nextItem;
        }

        return items;
    }


    // ============================================================
    // DRAG START
    // ============================================================

    private void OnDragStart(
        int index,
        bool fromLeft)
    {
        DraggedIndex = index;
        DraggedFromLeft = fromLeft;
    }


    // ============================================================
    // DRAG END
    // ============================================================

    private void OnDragEnd()
    {
        DraggedIndex = null;
    }


    // ============================================================
    // DROP TO LEFT
    // ============================================================

    private async Task OnDropToLeft()
    {
        if (DraggedIndex is null)
            return;


        // Item already belongs to left list.
        if (DraggedFromLeft)
        {
            DraggedIndex = null;
            return;
        }


        var right = RightItems.ToList();
        var left = LeftItems.ToList();

        var index = DraggedIndex.Value;

        if (index < 0 || index >= right.Count)
            return;

        var item = right[index];

        right.RemoveAt(index);
        left.Add(item);

        LeftItems = left;
        RightItems = right;


        // Update selection
        SelectedLeftItems.Clear();
        SelectedRightItems.Clear();

        SelectedLeftItems.Add(item);


        DraggedIndex = null;

        await NotifyChanges();
    }


    // ============================================================
    // DROP TO RIGHT
    // ============================================================

    private async Task OnDropToRight()
    {
        if (DraggedIndex is null)
            return;


        // Item already belongs to right list.
        if (!DraggedFromLeft)
        {
            DraggedIndex = null;
            return;
        }


        var left = LeftItems.ToList();
        var right = RightItems.ToList();

        var index = DraggedIndex.Value;

        if (index < 0 || index >= left.Count)
            return;

        var item = left[index];

        left.RemoveAt(index);
        right.Add(item);

        LeftItems = left;
        RightItems = right;


        // Update selection
        SelectedLeftItems.Clear();
        SelectedRightItems.Clear();

        SelectedRightItems.Add(item);


        DraggedIndex = null;

        await NotifyChanges();
    }


    // ============================================================
    // NOTIFY PARENT
    // ============================================================

    private async Task NotifyChanges()
    {
        await LeftItemsChanged.InvokeAsync(LeftItems);
        await RightItemsChanged.InvokeAsync(RightItems);
    }
}