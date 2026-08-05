using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Std;
using Unity.Robotics.UrdfImporter.Control; // Importamos el namespace del Controller

public class BridgeStatusSubscriber : MonoBehaviour
{
    [Header("Configuración")]
    public string topicName = "/teleop_bridge_status";

    private ROSConnection ros;

    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.Subscribe<BoolMsg>(topicName, OnStatusReceived);
    }

    void OnStatusReceived(BoolMsg msg)
    {
        // En lugar de guardar los datos aquí, se los inyectamos directamente al Controller
        Controller.BridgeOk = msg.data;
        Controller.HasReceivedStatus = true;
    }
}