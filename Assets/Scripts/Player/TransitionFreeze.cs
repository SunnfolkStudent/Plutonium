using System.Collections;
using UnityEngine;

public class TransitionFreeze : MonoBehaviour
{
    private float startTime = 1.3f;
    private PlayerController _playerController;
    private bool hasStarted = false;

    private void Start()
    {
        _playerController = GetComponent<PlayerController>();
        
        _playerController.enabled = false;
        if (!hasStarted)
        { 
            StartCoroutine(Timer(startTime));
            hasStarted = true;
        }
    }
    
    private IEnumerator Timer(float duration)
    {
        yield return new WaitForSeconds(duration);
        _playerController.enabled = true;
    }
    
}
