using UnityEngine;

public class Player : MonoBehaviour
{
    float moveX;
    float moveZ;

    bool jump;
    bool isJump;

    public float speed;
    public float jumpPower;

    Vector3 moveVec;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        GetInput();
        Move();
        Jump();
    }

    void GetInput()
    {
        moveX = Input.GetAxis("Horizontal");
        moveZ = Input.GetAxis("Vertical");
        jump = Input.GetButtonDown("Jump");
    }

    void Move()
    {
        moveVec = new Vector3(moveX, 0, moveZ).normalized;
        transform.position += moveVec * speed * Time.deltaTime;
    }

    void Jump()
    {
        if (jump && !isJump)
        {
            rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
            isJump = true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Floor")
        {
            isJump = false;
        }
    }
}