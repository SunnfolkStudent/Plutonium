using UnityEngine;
using System.Collections;

public class ArrowShot : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoint;
    [SerializeField] private float timeBetweenShots = 2f;
    private float _shotTimer;
    [SerializeField] private GameObject arrow;

    private float startTime = 1.3f;
    private ArrowShot _arrowShot;
    private bool hasStarted = false;

    private void Awake()
    {
        _arrowShot = GetComponent<ArrowShot>();
        
        _arrowShot.enabled = false;
        if (!hasStarted)
        { 
            StartCoroutine(Timer(startTime));
            hasStarted = true;
        }
    }
    
    private IEnumerator Timer(float duration)
    {
        yield return new WaitForSeconds(duration);
        _arrowShot.enabled = true;
    }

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
        for (int i = 0; i < spawnPoint.Length; i++)
        {
            Instantiate(arrow, spawnPoint[i].position,  spawnPoint[i].rotation);
        }
        _shotTimer = Time.deltaTime + timeBetweenShots;

        // play sfx arrow shoot
        FMODUnity.RuntimeManager.PlayOneShot(FMODUnity.RuntimeManager.PathToEventReference("event:/sfx/hazards/arrow_shot"));
    }
    
    
}
