using System.Reflection.Emit;
using UnityEngine;

public class InputGyroExample : MonoBehaviour
{
    Gyroscope m_Gyro;

    private void Start()
    {
        m_Gyro = Input.gyro;
        m_Gyro.enabled = true;
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 60;
        GUI.Label(new Rect(Screen.width * 0.1f, Screen.height * 0.1f, Screen.width * 0.8f, Screen.height * 0.1f),"Gyro rotation rate " + m_Gyro.rotationRate, style);
        //GUI.Label(new Rect(500, 300, 300, 200), "Gyro rotation rate " + m_Gyro.rotationRate);
        //GUI.Label(new Rect(500, 300, 300, 200), "Gyro rotation Attitude " + m_Gyro.attitude);
        //GUI.Label(new Rect(500, 300, 300, 200), "Gyro enabled " + m_Gyro.enabled);
    }
}
