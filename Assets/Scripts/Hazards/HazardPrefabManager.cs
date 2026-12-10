using UnityEngine;
using UnityEngine.Splines;

public class HazardPrefabManager : MonoBehaviour
{
    public HazardState hazardState;
    public HazardState hazardState2;
    private GameObject _hazardObject;

    private void Awake()
    {
        _hazardObject = GetComponent<Rigidbody2D>().gameObject;
    }

    private void OnEnable()
    {
        if (HazardManager.Instance != null && !HazardManager.Instance.sceneHazards.Contains(_hazardObject))
        {
            HazardManager.Instance.sceneHazards.Add(_hazardObject);
        }
    }

    private void OnDisable()
    {
        if (HazardManager.Instance != null)
        {
            HazardManager.Instance.sceneHazards.Remove(_hazardObject);
        }
    }

    // private void Start()
    // {
    //     switch (hazardState)
    //     {
    //         case HazardState.Slow:
    //             _hazardObject.tag = "SlowHazard";
    //             break;
    //         case HazardState.Damage:
    //             _hazardObject.tag = "DamageHazard";
    //             break;
    //         case HazardState.Stun:
        //         _hazardObject.tag = "StunHazard";
        //         break;
        //     case HazardState.Move:
        //         _hazardObject.tag = "Barell";
        //         break;
        //     default:
        //         _hazardObject.tag = "Untagged";
        //         break;
        // }
        //
        // switch (hazardState2)
        // {
        //     case HazardState.Slow:
        //         _hazardObject.tag = "SlowHazard";
        //         break;
        //     case HazardState.Damage:
        //         _hazardObject.tag = "DamageHazard";
        //         break;
        //     case HazardState.Stun:
        //         _hazardObject.tag = "StunHazard";
        //         break;
        //     case HazardState.Move:
        //         _hazardObject.tag = "Barell";
        //         break;
        //     default:
        //         _hazardObject.tag = "Untagged";
        //         break;
        // }
    // }

    // private void OnCollisionEnter2D(Collision2D collision)
    // {
    //     if(!collision.gameObject.CompareTag("Player") && !collision.gameObject.layer.Equals(LayerMask.NameToLayer("Hazard")))
    //     {
    //         if(!gameObject.CompareTag("Hazard/Barell") && !gameObject.CompareTag("Hazard/Firebar") && !gameObject.CompareTag("Hazard/SlowHazard"))
    //         {
    //             Destroy(_hazardObject);
    //         }
    //     }
    //}
    
}

public enum HazardState
{
    Move,
    Slow,
    Stun,
    Damage
}
