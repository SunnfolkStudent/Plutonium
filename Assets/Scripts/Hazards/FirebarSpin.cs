using System;
using UnityEngine;

public class FirebarSpin : MonoBehaviour
{
   [SerializeField] private Transform anchorPoint;
   [SerializeField] private float rotationSpeed;
   private Rigidbody2D _rb;

   private void Awake()
   {
      _rb = GetComponent<Rigidbody2D>();
   }

   private void Update()
   {
      Spin();
   }
   private void Spin()
   {
      transform.RotateAround(transform.parent.position, Vector3.forward, rotationSpeed * Time.deltaTime);
   }
}
