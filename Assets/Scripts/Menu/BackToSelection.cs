using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BackToSelection : MonoBehaviour
{
    public static BackToSelection Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this);
    }
    private void Update()
    {
        //Debug.Log("Working");
        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            //Debug.Log("WORRRK");
            Destroy(GameObject.Find("CharacterSelectManager"));
            SceneManager.LoadScene(0);
        }
    }
}
