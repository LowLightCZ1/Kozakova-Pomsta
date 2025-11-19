using System;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    private Pointer pointer;
    // Read another script

    [SerializeField] private string targetTag = "Pickable";
    [SerializeField] private string useTag = "Usable";

    private GameObject handObject;
    private Array targetObjects;
    private Array useObjects;

    public Transform Hand;
    private bool isInhand;

    void Start()
    {
        pointer = FindFirstObjectByType<Pointer>();

        targetObjects = GameObject.FindGameObjectsWithTag(targetTag);

        foreach (GameObject obj in targetObjects)
        {
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = false;
        }
    }

    void Update()
    {
        
        if (pointer && pointer.CurrentObject != null)
        {
            if (pointer.IsObjectPickable(pointer.CurrentObject))
            {
                Debug.Log("Current target is pickable!");
            }
            else 
            {
                Debug.Log("Nothing to pick");
            }
        }

            PickUp(Hand);
    }

    public void PickUp(Transform newParent)
    {
       if (Input.GetKeyUp(KeyCode.E))
       {
            handObject = pointer.CurrentObject;
            handObject.transform.parent = newParent;
            handObject.transform.localPosition = Vector3.zero;


            if (handObject.CompareTag(useTag))
            {
                handObject.transform.localRotation = Quaternion.Euler(ObjectRotation.handObject);
            }

            if (handObject.CompareTag(targetTag))
            {
                handObject.transform.localRotation = Quaternion.Euler(0, 0, 0);

            }


           Rigidbody rb = handObject.GetComponent<Rigidbody>();
           rb.isKinematic = true;
           rb.useGravity = false;
           isInhand = true;
       }

       if (Input.GetKeyUp(KeyCode.Q) && isInhand)
       {
           handObject.transform.SetParent(null);

           Rigidbody rb = handObject.GetComponent<Rigidbody>();

           rb.useGravity = true;
           rb.isKinematic = false;
       }
        
    }
}