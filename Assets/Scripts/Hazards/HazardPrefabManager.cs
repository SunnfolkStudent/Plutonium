using UnityEngine;

public class HazardPrefabManager : MonoBehaviour
{
    public HazardState hazardState;
    public HazardState hazardState2;
    private GameObject _hazardObject;

    private void Awake()
    {
        _hazardObject = GetComponent<Rigidbody2D>().gameObject;
    }

    private void Start()
    {
        switch (hazardState)
        {
            case HazardState.Slow:
                _hazardObject.tag = "SlowHazard";
                break;
            case HazardState.Damage:
                _hazardObject.tag = "DamageHazard";
                break;
            default:
                _hazardObject.tag = "Untagged";
                break;
        }

        switch (hazardState2)
        {
            case HazardState.Slow:
                _hazardObject.tag = "SlowHazard";
                break;
            case HazardState.Damage:
                _hazardObject.tag = "DamageHazard";
                break;
            default:
                _hazardObject.tag = "Untagged";
                break;
        }
    }
}

public enum HazardState
{
    Move,
    Slow,
    Damage
}
