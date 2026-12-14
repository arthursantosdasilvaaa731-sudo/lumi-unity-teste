using UnityEngine;

// Mostra "Olá da Lumi!" na tela (jogo de teste da Lumi AI)
public class OlaLumi : MonoBehaviour
{
    GUIStyle estilo;

    void OnGUI()
    {
        if (estilo == null)
        {
            estilo = new GUIStyle(GUI.skin.label);
            estilo.alignment = TextAnchor.MiddleCenter;
            estilo.fontSize = Mathf.RoundToInt(Screen.height * 0.07f);
            estilo.normal.textColor = new Color(0.2f, 0.6f, 1f);
        }
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "Olá da Lumi! (Unity)", estilo);
    }
}
