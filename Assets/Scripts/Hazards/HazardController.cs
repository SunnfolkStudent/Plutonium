using System;
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class HazardController : MonoBehaviour
{
    private HazardPrefabManager _hazardPrefabManager;
    private float _slowness;
    private float _damage;
    private float _moveSpeed = 2f;
    private bool _spawned = false;
    private Rigidbody2D _rigidbody;
    
    private Vector2 _moveDirection;

    private void Awake()
    {
        _hazardPrefabManager = GetComponent<HazardPrefabManager>();
    }
    private void Start()
    {
        for (int i = 0; i < HazardManager.Instance.hazards.Count; i++)
        {
            switch (_hazardPrefabManager.hazardState)
            {
                case HazardState.Move:
                    _rigidbody = GetComponent<Rigidbody2D>();
                    break;
                case HazardState.Slow:
                    _slowness = 1f;
                    break;
                case HazardState.Stun:
                    _slowness = 1f;
                    break;
                case HazardState.Damage:
                    _damage = 2f;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            switch (_hazardPrefabManager.hazardState2)
            {
                case HazardState.Move:
                    _rigidbody = GetComponent<Rigidbody2D>();
                    break;
                case HazardState.Slow:
                    _slowness = 1f;
                    break;
                case HazardState.Stun:
                    _slowness = 1f;
                    break;
                case HazardState.Damage:
                    _damage = 2f;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    private void Update()
    {
        for (int i = 0; i < HazardManager.Instance.hazards.Count; i++)
        {
            if (_hazardPrefabManager.hazardState == HazardState.Move ||_hazardPrefabManager.hazardState2 == HazardState.Move)
            {
                _moveDirection = new Vector2(1, 0);
                _rigidbody.linearVelocity = _moveDirection * _moveSpeed;
            }
        }
        
    }
    
}
