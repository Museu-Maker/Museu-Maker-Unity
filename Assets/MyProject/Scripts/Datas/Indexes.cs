using System;

public class Indexes {}

[Serializable]
public class ArtIndexItem
{
    public string id;
    public string title;
    public bool hasInformation;
    public bool hasAudioDescription;
}


[Serializable]
public class ArtIndex
{
    public int year;
    public ArtIndexItem[] items;
}

[Serializable]
public class VideoIndexItem
{
    public string id;
    public string title;
    public bool hasInformation;
    public bool hasAudioDescription;
}


[Serializable]
public class VideoIndex
{
    public int year;
    public VideoIndexItem[] items;
}
