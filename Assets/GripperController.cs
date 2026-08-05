using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Std; // StringMsg vive aquí

public class GripperController : MonoBehaviour
{
    [Header("Configuración")]
    public string topicName = "/vr_gripper_commands";

    private ROSConnection ros;

    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.RegisterPublisher<StringMsg>(topicName);
    }

    void Update()
    {
        // B (derecho) -> abrir gripper
        if (OVRInput.GetDown(OVRInput.Button.Two, OVRInput.Controller.RTouch))
        {
            SendCommand("open");
        }
        // A (derecho) -> cerrar gripper
        if (OVRInput.GetDown(OVRInput.Button.One, OVRInput.Controller.RTouch))
        {
            SendCommand("close");
        }
        // Y (izquierdo) -> apagar gripper
        if (OVRInput.GetDown(OVRInput.Button.Two, OVRInput.Controller.LTouch))
        {
            SendCommand("stop");
        }
    }

    private void SendCommand(string command)
    {
        StringMsg msg = new StringMsg(command);
        ros.Publish(topicName, msg);
        Debug.Log($"[GripperController] Comando enviado: {command}");
    }
}