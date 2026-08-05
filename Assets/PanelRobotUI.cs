using UnityEngine;
using TMPro;
using Unity.Robotics.UrdfImporter.Control; 

public class PanelRobotUI : MonoBehaviour
{
    [Header("Conexiones de UI")]
    public TextMeshProUGUI textoLink; 

    private void OnEnable()
    {
        Controller.OnLinkChanged += ActualizarIndicadorLink;
    }

    private void OnDisable()
    {
        Controller.OnLinkChanged -= ActualizarIndicadorLink;
    }


    public void ActualizarIndicadorLink(int numeroLink)
    {
        if (textoLink != null)
        {
            textoLink.text = $"LINK ({numeroLink})";
        }
    }
}