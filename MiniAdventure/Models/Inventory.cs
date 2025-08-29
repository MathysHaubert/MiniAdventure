using MiniAdventure.Exceptions.Inventory;
using MiniAdventure.Interfaces;

namespace MiniAdventure.Models;

public class Inventory(Player player)
{
    private readonly Player _player = player;
    public int MaxWeight { get; set; } = 10;
    private readonly Dictionary<string, IItem> _items = new();

    public IItem? SearchIItem(string itemKey)
    {
        _items.TryGetValue(itemKey, out var item);
        return item;
    }

    public void AddItemToInventory(IItem item)
    {
        try {
            _items.TryAdd(item.itemKey, item);
        } catch {
            throw new ItemAlreadyInInventoryException(item.itemKey);
        }
    }
}