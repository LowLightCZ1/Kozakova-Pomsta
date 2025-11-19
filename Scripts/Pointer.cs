using UnityEngine;

public class Pointer : MonoBehaviour
{
    public bool IsPickable = false;
    private GameObject currentObject;

    public float mouseSensitivity = 100f;
    public Transform cameraBody;
    float xRotation = 0;
    public LayerMask Pickable;
    public bool IsObjectPickable(GameObject obj)
    {
        return obj.CompareTag("Pickable");
    }
    public GameObject CurrentObject => currentObject;

    void Update()
    {
        RotatePointer();
        PointerLine();
    }

    public void RotatePointer()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        cameraBody.Rotate(Vector3.up * mouseX);
    }

    public void PointerLine()
    {
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hit, 2f, Pickable))
        {
            Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * hit.distance, Color.green);
            IsPickable = true;
            currentObject = hit.collider.gameObject;

        }
        else
        {
            Debug.DrawRay(transform.position, transform.forward * 2f,Color.red);
            currentObject = null;
            IsPickable = false;
        }
    }
}
