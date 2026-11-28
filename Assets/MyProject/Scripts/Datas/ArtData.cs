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
    public bool hasAudioDescription;
    public bool hasInformation;
    public bool HasInfo => hasInformation;
}

[System.Serializable]
public class ArtList
{
    public ArtData[] arts;
}
