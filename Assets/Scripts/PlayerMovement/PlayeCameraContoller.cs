using UnityEngine;


public class PlayeCameraContoller : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float maxAngle = 80f;
    private float xRotation;



    void Start()
    {

        Cursor.lockState = CursorLockMode.Locked;

    }

    void Update()
    {


        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");


        xRotation -= mouseY;


        xRotation = Mathf.Clamp(xRotation, -maxAngle, maxAngle);
        transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        player.Rotate(Vector3.up * mouseX);



    }
}
