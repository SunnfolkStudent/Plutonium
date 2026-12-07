// using UnityEngine;
//
// public class TransparencyController : MonoBehaviour
// {
//     public Material myMaterial;
//
//     [Range(0f, 1f)] 
//     public float alpha = 1f;
//
//     private Color myColor; 
//     
//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {
//         myColor = myMaterial.color; 
//     }
//
//     // Update is called once per frame
//     void Update()
//     {
//         myColor.a = alpha; 
//         
//         myMaterial.color = new Color(myMaterial.color.r, myMaterial.color.g, myMaterial.color.b, alpha);    
//     }
// }

// CTRL + ALT + / 