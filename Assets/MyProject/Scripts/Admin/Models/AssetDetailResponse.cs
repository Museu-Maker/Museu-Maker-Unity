using System.Collections.Generic;

[System.Serializable]
public class AssetDetailResponse
{
    public string id;

    public int year;

    public string title;

    public string description;

    public string author;

    public List<string> techniques;

    public string imageUrl;

    public string thumbUrl;
}