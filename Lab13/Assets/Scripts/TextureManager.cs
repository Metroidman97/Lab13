using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class TextureManager
{
    private const string webImage1URL = "";
    private const string webImage2URL = "";
    private const string webImage3URL = "";

    private Texture2D webImage1 = null;
    private Texture2D webImage2 = null;
    private Texture2D webImage3 = null;

    public IEnumerator DownloadImage(Action<Texture2D> callback)
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(webImage1URL);
        yield return request.SendWebRequest();
        callback(DownloadHandlerTexture.GetContent(request));
    }
}
