using UnityEngine;

public class ProjectileShoot : MonoBehaviour
{
    public GameObject ProjectilePrefab; 

    public void Shoot()
    {
        Instantiate(ProjectilePrefab, transform.position, Quaternion.identity);
    }
}


