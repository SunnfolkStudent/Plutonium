using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class HapticsManager : MonoBehaviour
{
    public static HapticsManager Instance { get; private set; }
    private PlayerDamage _playerDamage;
    public float hapticsTime = 0.1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

    }

    public void StartHaptics()
    {
        StartCoroutine(Haptics());
    }

    private IEnumerator Haptics()
    {
        if(Gamepad.current != null)
        {
            Gamepad gamepad = Gamepad.current;
            Gamepad.current.SetMotorSpeeds(0.25f, 0.75f);
            Debug.Log("vrrrrrrr");
            yield return new WaitForSecondsRealtime(hapticsTime);
            Gamepad.current.SetMotorSpeeds(0f, 0f);
            Debug.Log("stoooooop");
        }
    }
}
