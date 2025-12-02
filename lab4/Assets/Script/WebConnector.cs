using UnityEngine;
using System.Runtime.InteropServices;

public class WebConnector : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void HelloString(string str);

    public void TestJS()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        HelloString("Hello from Unity!");
#endif
    }

    void Start()
    {
        TestJS();
    }
}
