// using JetBrains.Annotations;
using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public Camera cam;
    public float xSensitivity = 30f;
    public float ySensitivity = 30f;

    private float _xRotation = 0f;

    public void ProcessLook(Vector2 input) {
        float mouseX = input.x;
        float mouseY = input.y;

        //calculate camera rotation for looking up and down
        _xRotation -= (mouseY * ySensitivity * Time.deltaTime);
        _xRotation = Mathf.Clamp(_xRotation, -80f, 80f);

        //apply this to our camera transform
        cam.transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

        //rotate player to look left and right
        //we want to rotate around the y axis to look left and right, hence we use Vector3.up
        transform.Rotate(xSensitivity * mouseX * Time.deltaTime * Vector3.up);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
