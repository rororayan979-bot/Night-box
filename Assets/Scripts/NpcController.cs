using UnityEngine;

public class NpcController : MonoBehaviour
{
    private Vector3 direction;
    private float turnTimer;

    private void Start()
    {
        direction = Random.insideUnitSphere;
        direction.y = 0f;
        direction.Normalize();
    }

    private void Update()
    {
        turnTimer -= Time.deltaTime;
        if (turnTimer <= 0f)
        {
            direction = Quaternion.Euler(0f, Random.Range(-150f, 150f), 0f) * direction;
            turnTimer = Random.Range(2f, 5f);
        }

        transform.position += direction * 1.25f * Time.deltaTime;
        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(direction), 5f * Time.deltaTime);

        if (transform.position.magnitude > 78f)
            direction = -transform.position.normalized;
    }

    public void ReactToHit()
    {
        transform.position += transform.forward * -2f;
    }
}
