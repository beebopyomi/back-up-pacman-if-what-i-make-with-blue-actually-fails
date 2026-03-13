using System;
using UnityEngine;

public class framereate : MonoBehaviour
{
    GUIStyle style;
    void Start()
    {
        style = new GUIStyle();
        style.fontSize = 40;
        style.normal.textColor = Color.lightGreen;
    }

    // Update is called once per frame
    void Update()
    {
        GUI.Label(new Rect(10, 10, 300, 100), "Hallo!", style);
    }
    void OnGUI()
    {
        float fps = 1.0f / Time.deltaTime;
        GUI.Label(new Rect(10, 10, 100, 20), "fps: " + Mathf.Round(fps));
        }
}
