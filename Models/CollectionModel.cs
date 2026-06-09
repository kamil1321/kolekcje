namespace CollectionManager.Models;

public class CollectionModel
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";

    public List<ItemModel> Items { get; set; } = new();
}
