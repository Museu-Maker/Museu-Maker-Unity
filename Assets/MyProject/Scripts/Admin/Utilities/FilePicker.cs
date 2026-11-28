using UnityEngine;
using SFB;


public class FilePicker : MonoBehaviour
{
    public static FilePicker Instance;


    private void Awake()
    {
        Instance = this;
    }



    public void PickImage(System.Action<string> callback)
    {
        var paths =
            StandaloneFileBrowser.OpenFilePanel(
                "Selecionar imagem",
                "",
                "jpg",
                false
            );


        if(paths.Length > 0)
        {
            callback?.Invoke(paths[0]);
        }
    }



    public void PickVideo(System.Action<string> callback)
    {
        var paths =
            StandaloneFileBrowser.OpenFilePanel(
                "Selecionar vídeo",
                "",
                "mp4",
                false
            );


        if(paths.Length > 0)
        {
            callback?.Invoke(paths[0]);
        }
    }

    public void PickAudio(System.Action<string> callback)
    {
        var paths = StandaloneFileBrowser.OpenFilePanel(
            "Selecionar audiodescrição",
            "",
            "mp3",
            false
        );

        if(paths.Length > 0)
            callback?.Invoke(paths[0]);
    }
}
