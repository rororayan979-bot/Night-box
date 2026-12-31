using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 10f, -12f);
    public float positionSmooth = 5f;
    public float rotationSmooth = 8f;

    private void LateUpdate()
    {
        var player = GameObject.Find("Player");
        if (player != null && !player.activeInHierarchy)
        {
            target = null;
            foreach (var vehicle in FindObjectsOfType<VehicleController>())
            {
                if (vehicle.IsOccupied)
                {
                    target = vehicle.transform;
                    break;
                }
            }
        }
        else if (player != null)
        {
            target = player.transform;
        }
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition,
            positionSmooth * Time.deltaTime);

        Quaternion desiredRotation = Quaternion.LookRotation(target.position - transform.position,
            Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
            rotationSmooth * Time.deltaTime);
    }
}
