using UnityEngine;

public class HazardPrefabManager : MonoBehaviour
{
    public HazardState hazardState;
    public HazardState hazardState2;
    private GameObject _hazardObject;

    private void Awake()
    {
        _hazardObject = GetComponent<GameObject>();
    }
}

public enum HazardState
{
    Move,
    Slow,
    Damage
}
