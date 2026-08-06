using System;
using System.Collections.Generic;


[Serializable]
public class UploadFormData
{
    public string id;
    
    public int year;

    public UploadType type;

    public string title;

    public string description;

    public string author;

    public List<string> techniques = new();
}



public enum UploadType
{
    Art,
    Video
}