[System.Serializable]
public class VideoData
{
    public string id;
    public string title = "";
    public string link = "";

    public bool HasLink => !string.IsNullOrWhiteSpace(link);
}

[System.Serializable]
public class VideoList
{
    public VideoData[] videos;
}