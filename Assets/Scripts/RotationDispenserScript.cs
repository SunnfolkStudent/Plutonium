using UnityEngine;
public class RotationDispenserScript : MonoBehaviour
{
    public float rotationsPerMinute = 10f;
    void Update()
    {
        transform.Rotate(0, 0, 6f * rotationsPerMinute * Time.deltaTime, 0f);
    }
}
