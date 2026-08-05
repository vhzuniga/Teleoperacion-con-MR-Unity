using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Sensor; // Importa el tipo de mensaje estándar de ROS

public class VRToROSPublisher : MonoBehaviour
{
    ROSConnection ros;

    // El tópico al que ROS 2 estará escuchando
    public string topicName = "/vr_teleop_commands";

    [Header("Robot Joints (Asignar en el Inspector)")]
    // Aquí arrastrarás estrictamente las 6 articulaciones de tu robot
    public ArticulationBody[] robotJoints = new ArticulationBody[6];

    // Asegúrate de que estos nombres coincidan exactamente con los nombres de los links/joints en tu archivo URDF de ROS 2
    public string[] jointNames = { "joint_1", "joint_2", "joint_3", "joint_4", "joint_5", "joint_6" };

    [Header("Configuración de Publicación")]
    public float publishRate = 0.1f; // Envía datos 10 veces por segundo
    private float timer;

    void Start()
    {
        // Iniciamos la comunicación entre Unity y Ros2
        ros = ROSConnection.GetOrCreateInstance();
        ros.RegisterPublisher<JointStateMsg>(topicName);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= publishRate)
        {
            PublishJointPositions();
            timer = 0;
        }
    }

    void PublishJointPositions()
    {
        JointStateMsg msg = new JointStateMsg();
        msg.name = jointNames;
        msg.position = new double[6];

        for (int i = 0; i < 6; i++)
        {
            if (robotJoints[i] != null)
            {
                // Unity guarda jointPosition en radianes, lo cual es perfecto porque ROS 2 usa radianes nativamente
                msg.position[i] = robotJoints[i].jointPosition[0];
            }
        }

        // Enviamos el mensaje al endpoint
        ros.Publish(topicName, msg);
    }
}