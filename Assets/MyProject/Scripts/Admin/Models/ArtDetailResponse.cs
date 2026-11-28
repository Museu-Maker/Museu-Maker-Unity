using System;
using System.Collections.Generic;

[Serializable]
public class ArtDetailResponse
{
    public string id;

    public int year;

    public string title;

    public string description;

    public string author;

    public List<string> techniques = new();

    public string mediaBase64;
    public bool hasAudioDescription;
}
