using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateByKey : MonoBehaviour
{
    public float angleOverDistance;
    public Transform CameraHolder;
    private float pitch;
    public float minPitch;
    public float maxPitch;
    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;   
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateYaw();
    }
    private void UpdateYaw()
    {
        float mouseX = Input.GetAxis("Horizontal");
        float mouseY = Input.GetAxis("Vertical");
        float yaw = mouseX * angleOverDistance * Time.deltaTime;
        transform.Rotate(0, yaw, 0);
    }
    private void UpdatePitch()
    {
        float mouseY = Input.GetAxis("MouseY");
        float detalPitch = -mouseY * angleOverDistance;
        pitch = Mathf.Clamp(pitch + detalPitch,minPitch,maxPitch);
        CameraHolder.localEulerAngles = new Vector3(pitch,0,0); 
    }
}
