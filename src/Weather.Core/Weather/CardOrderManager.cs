using Weather.Core.Models;

namespace Weather.Core.Weather;

public sealed class CardOrderManager
{
    private readonly List<string> _order;

    public CardOrderManager(IEnumerable<string>? stored = null)
    {
        _order = [..Normalize(stored)];
    }

    public IReadOnlyList<string> Order => _order;

    public bool MoveUp(string id) => Move(id, -1);

    public bool MoveDown(string id) => Move(id, 1);

    public void Reset()
    {
        _order.Clear();
        _order.AddRange(DashboardCards.DefaultOrder);
    }

    public static IReadOnlyList<string> Normalize(IEnumerable<string>? stored)
    {
        var result = new List<string>();
        if (stored is not null)
        {
            foreach (var id in stored)
            {
                if (DashboardCards.DefaultOrder.Contains(id) && !result.Contains(id))
                {
                    result.Add(id);
                }
            }
        }

        foreach (var id in DashboardCards.DefaultOrder)
        {
            if (!result.Contains(id))
            {
                result.Add(id);
            }
        }

        return result;
    }

    private bool Move(string id, int delta)
    {
        var index = _order.IndexOf(id);
        var target = index + delta;
        if (index < 0 || target < 0 || target >= _order.Count)
        {
            return false;
        }

        (_order[index], _order[target]) = (_order[target], _order[index]);
        return true;
    }
}
