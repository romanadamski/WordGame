using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public static class UrlUtils
{
    private const string URL_PREFIX = "https://www.google.com/search?q=";
    private const string URL_POSTFIX = "+po+polsku";

    public static string TMPLinkId = "translate";

    public static UnityEvent OnInternetConnected { get; private set; } = new();

    private static bool hasInternet = false;

    public static void GoToTranslateUrl(string word)
    {
        var url = $"{URL_PREFIX}{word}{URL_POSTFIX}";
        Application.OpenURL(url);
    }

    public static IEnumerator GetTranslatedWord(string word, System.Action<string> callback)
    {
        var url = "https://translate.googleapis.com/translate_a/single?client=gtx&sl=en&tl=pl&dt=t&q=" + word;

        UnityWebRequest request = UnityWebRequest.Get(url);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            var response = request.downloadHandler.text;
            callback?.Invoke(response.Split('"')[1]);
        }
        else
        {
            callback?.Invoke("");
        }
    }

    public static IEnumerator WaitForInternet()
    {
        hasInternet = false;
        while (!hasInternet)
        {
            using (UnityWebRequest request = UnityWebRequest.Get("https://www.google.com"))
            {
                request.timeout = 5;
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    hasInternet = true;

                    OnInternetConnected?.Invoke();
                    yield break;
                }
            }

            yield return new WaitForSeconds(2f);
        }
    }
}
