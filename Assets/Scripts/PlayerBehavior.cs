using UnityEngine;

public class PlayerBehavior : MonoBehaviour
{
    CharacterController controller;
    public GameObject playerCamera; //must be connected to Unity Object(thats what the public does).

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float forward_speed = 10f;
        float side_speed = 5f;
        float rotation_about_Y = 500;
        float rotation_about_X = -500;

        rotation_about_X *= Input.GetAxis("Mouse Y") * Time.deltaTime;
        playerCamera.transform.Rotate(new Vector3(rotation_about_X,0,0));

        rotation_about_Y*= Input.GetAxis("Mouse X") * Time.deltaTime;
        transform.Rotate(new Vector3(0, rotation_about_Y, 0));

        forward_speed *= Input.GetAxis("Vertical")*Time.deltaTime;// input can be -1,0 or 1
        side_speed *= Input.GetAxis("Horizontal") * Time.deltaTime;
        //transform.Translate(new Vector3(side_speed,0, forward_speed));   

        Vector3 motion = new Vector3(side_speed, -0.5f, forward_speed);
        motion = transform.TransformDirection(motion); //transforms local coordinates
        controller.Move(motion); //uses the global coordinates

    }
}
