[System.Serializable]
public class ArtData
{
    public string id;
    public int year;
    public string title;
    public string description;
    public string author;
    public string[] techniques;
    public string mediaBase64;
    public bool HasInfo => !string.IsNullOrWhiteSpace(title) || !string.IsNullOrWhiteSpace(description);
}

[System.Serializable]
public class ArtList
{
    public ArtData[] arts;
}