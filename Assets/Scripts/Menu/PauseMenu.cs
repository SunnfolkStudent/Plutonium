using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    private Canvas _canvas;
    private bool _isPaused;

    private void Awake()
    {
        _canvas = GetComponent<Canvas>();
        _canvas.enabled = false;
    }
    private void Update()
    {
        if(Gamepad.all.Count > 0 && Gamepad.current.selectButton.wasPressedThisFrame)
        {
            if (!_isPaused)
            {
                _canvas.enabled = false;
                _isPaused = true;
                Time.timeScale = 0;
                Debug.Log(Time.timeScale);
            }
            else
            {
                _canvas.enabled = true;
                _isPaused = false;
                Time.timeScale = 1;
                Debug.Log(Time.timeScale);
            }
        }
    }

    private void OnDisable()
    {
        Time.timeScale = 1;
    }
}
