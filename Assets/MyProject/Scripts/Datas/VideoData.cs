[System.Serializable]
public class VideoData
{
    public string id;
    public string title = "";
    public string description = "";
    public string technique = "";
    public string author = "";
    public string link = "";

    public bool HasInfo => !string.IsNullOrWhiteSpace(description);
    public bool HasLink => !string.IsNullOrWhiteSpace(link);
}

[System.Serializable]
public class VideoList
{
    public VideoData[] videos;
}