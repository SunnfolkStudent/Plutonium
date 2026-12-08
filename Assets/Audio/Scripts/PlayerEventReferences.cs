using UnityEngine;
using System;
using System.Linq;
using FMODUnity;

public class PlayerEventReferences : MonoBehaviour
{
    [SerializeField] public EventReference[] Dashes = {};
    [SerializeField] public EventReference DashParry;
    [SerializeField] public EventReference[] Throws = {};
}