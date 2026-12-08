using UnityEngine;

public class ArrowShot : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float timeBetweenShots = 2f;
    private float _shotTimer;
    [SerializeField] private GameObject arrow;
    

    private void Update()
    {
        _shotTimer -= Time.deltaTime;
        if (Time.deltaTime > _shotTimer)
        {
            Shoot();
        }
        
    }

    private void Shoot()
    {
        Instantiate(arrow, spawnPoint.position, spawnPoint.rotation);
        _shotTimer = Time.deltaTime + timeBetweenShots;
    }
    
    
}
