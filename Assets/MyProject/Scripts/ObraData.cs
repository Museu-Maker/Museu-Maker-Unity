[System.Serializable]
public class ObraData
{
    public string id;
    public string titulo;
    public string descricao;
    public string tecnica;
    public string autor;
}

[System.Serializable]
public class ListaDeObras
{
    public ObraData[] obras;
}