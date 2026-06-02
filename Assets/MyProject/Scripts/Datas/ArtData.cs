[System.Serializable]
public class ArtData
{
    public string id;
    public string title = "";
    public string description = "";
    public string technique = "";
    public string author = "";

    public bool HasInfo => !string.IsNullOrWhiteSpace(title) || !string.IsNullOrWhiteSpace(description);
}

[System.Serializable]
public class ArtList
{
    public ArtData[] arts;
}