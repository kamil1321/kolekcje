using CollectionManager.Models;

namespace CollectionManager.Services;

public static class FileService
{
    static readonly string FilePath =
        Path.Combine(FileSystem.AppDataDirectory, "collections.txt");

    public static string GetPath() => FilePath;

    public static void Save(List<CollectionModel> collections)
    {
        List<string> lines = new();

        foreach (var collection in collections)
        {
            lines.Add($"COLLECTION|{collection.Name}|{collection.Type}");

            foreach (var item in collection.Items)
            {
                lines.Add($"ITEM|{item.Name}|{item.Description}");
            }

            lines.Add("END");
        }

        File.WriteAllLines(FilePath, lines);
    }

    public static List<CollectionModel> Load()
    {
        List<CollectionModel> collections = new();

        if (!File.Exists(FilePath))
            return collections;

        CollectionModel? current = null;

        foreach (var line in File.ReadAllLines(FilePath))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            char separator = line.Contains('|') ? '|' : ';';
            var parts = line.Split(separator);

            if (parts.Length < 1)
                continue;

            switch (parts[0])
            {
                case "COLLECTION" when parts.Length >= 3:
                    current = new CollectionModel
                    {
                        Name = parts[1],
                        Type = parts[2]
                    };
                    collections.Add(current);
                    break;

                case "ITEM" when parts.Length >= 3 && current != null:
                    current.Items.Add(new ItemModel
                    {
                        Name = parts[1],
                        Description = parts[2]
                    });
                    break;

                case "END":
                    current = null;
                    break;
            }
        }

        return collections;
    }
}
