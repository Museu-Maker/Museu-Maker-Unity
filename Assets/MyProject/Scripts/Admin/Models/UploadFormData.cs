using System;
using System.Collections.Generic;


[Serializable]
public class UploadFormData
{
    public string id;
    
    public int year;

    public AdminAssetType type;

    public string title;

    public string description;

    public string author;

    public List<string> techniques = new();
}



public enum AdminAssetType
{
    Art,
    Video
}