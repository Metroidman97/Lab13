using System;
using System.Collections;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.Networking;

public class TextureManager : MonoBehaviour
{
    private const string webImage1URL = "https://cdn.britannica.com/34/235834-050-C5843610/two-different-breeds-of-cats-side-by-side-outdoors-in-the-garden.jpg";
    private const string webImage2URL = "https://e.snmc.io/lk/f/x/075b7ccc35a75b3f1d19ddd78aff94a7/8879220";
    private const string webImage3URL = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ5qGIniSF1tZ6o5ZVMvdEvmi13rxmxRwEkEHpreMzc5A&s=10";

    private Texture2D webImage1;
    private Texture2D webImage2;
    private Texture2D webImage3;

    private IEnumerator DownloadImage(Action<Texture2D> callback, int imageID)
    {
        UnityWebRequest request;

        switch (imageID)
        {
            case 0:
                request = UnityWebRequestTexture.GetTexture(webImage1URL);
                break;
            case 1:
                request = UnityWebRequestTexture.GetTexture(webImage2URL);
                break;
            case 2:
                request = UnityWebRequestTexture.GetTexture(webImage3URL);
                break;
            default:
                Debug.LogError("Invalid image id");
                request = null;
                break;
                
        }
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.ConnectionError)
        {
            Debug.LogError($"network problem: {request.error}");
        }
        else if (request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError($"response error: {request.responseCode}");
        }
        else
        {
            switch (imageID)
            {
                case 0:
                    webImage1 = DownloadHandlerTexture.GetContent(request);
                    break;
                case 1:
                    webImage2 = DownloadHandlerTexture.GetContent(request);
                    break;
                case 2:
                    webImage3 = DownloadHandlerTexture.GetContent(request);
                    break;
                default:
                    Debug.LogError("Invalid image id");
                    break;

            }

            callback(DownloadHandlerTexture.GetContent(request));
        }
    }

    private IEnumerator GetLoadedImage(Action<Texture2D> callback, int imageID)
    {
        switch (imageID)
        {
            case 0:
                callback(webImage1);
                break;
            case 1:
                callback(webImage2);
                break;
            case 2:
                callback(webImage3);
                break;
            default:
                Debug.LogError("Invalid image id");
                callback(webImage1);
                break;

        }
        yield break;
    }

    public IEnumerator GetWebImage(Action<Texture2D> callback, int imageID)
    {
        switch (imageID)
        {
            case 0:
                if (webImage1 != null)
                {
                    Debug.Log("Image already loaded");
                    return GetLoadedImage(callback, imageID);
                }
                else
                {
                    Debug.Log("Loading new image");
                    return DownloadImage(callback, imageID);
                }
            case 1:
                if (webImage2 != null)
                {
                    Debug.Log("Image already loaded");
                    return GetLoadedImage(callback, imageID);
                }
                else
                {
                    Debug.Log("Loading new image");
                    return DownloadImage(callback, imageID);
                }
            case 2:
                if (webImage3 != null)
                {
                    Debug.Log("Image already loaded");
                    return GetLoadedImage(callback, imageID);
                }
                else
                {
                    Debug.Log("Loading new image");
                    return DownloadImage(callback, imageID);
                }
            default:
                Debug.LogError("Invalid image id");
                return DownloadImage(callback, 0);
        }
    }
}
