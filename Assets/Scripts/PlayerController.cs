using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform cam;               // arrastra aquí la Main Camera
    public float speed = 6f, jump = 1.2f, sens = 2f;
    CharacterController cc;
    float yVel, pitch;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * sens, -85f, 85f);
        cam.localRotation = Quaternion.Euler(pitch, 0, 0);
        transform.Rotate(0, Input.GetAxis("Mouse X") * sens, 0);

        yVel = cc.isGrounded ? -1f : yVel + Physics.gravity.y * Time.deltaTime;
        if (cc.isGrounded && Input.GetButtonDown("Jump"))
            yVel = Mathf.Sqrt(jump * -2f * Physics.gravity.y);

        Vector3 move = transform.right * Input.GetAxis("Horizontal") + transform.forward * Input.GetAxis("Vertical");
        cc.Move((move * speed + Vector3.up * yVel) * Time.deltaTime);
    }
}