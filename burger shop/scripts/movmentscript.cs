using UnityEngine;

public class movmentscript : MonoBehaviour
{
    public float movespeed = 10f;
    public float jumpForce = 5f;

    private Rigidbody rb;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Left/Right movement
        if (Input.GetKey(KeyCode.A))
            transform.position -= transform.right * movespeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.D))
            transform.position += transform.right * movespeed * Time.deltaTime;

        // Forward/Backward (optional)
        if (Input.GetKey(KeyCode.W))
            transform.position += transform.forward * movespeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.S))
            transform.position -= transform.forward * movespeed * Time.deltaTime;

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    // Detect when player hits the ground
    void OnCollisionEnter(Collision collision)
    {
        // You can add a tag check for the ground if needed
        isGrounded = true;
    }
}
