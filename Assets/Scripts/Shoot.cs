using UnityEngine;

public class Shoot : MonoBehaviour
{
    public float range = 100f, fireRate = 8f;
    float next;

    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= next)
        {
            next = Time.time + 1f / fireRate;
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, range))
                Debug.Log("Impacto en " + hit.collider.name);
        }
    }
}