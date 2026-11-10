using UnityEngine;
using UnityEngine.InputSystem;
public class FLAPPYMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Vector2 move;

    [SerializeField] float speed = 5f;
    Rigidbody rb;
    [SerializeField] float jumpForce = 10;
    bool jump;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Physics.gravity = new Vector3(0, -9.81f, 0);
    }

    // Update is called once per frame
    void Update()
    {
         Move();
         
         if (jump)
         {
             Jump();
             jump = false;
         }
    }
    private void Move()
    {
        // Aquí puedes usar la variable 'move' para mover al jugador
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
    private void Jump()
    {
        Debug.Log("Jumping!");
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse); // Implementa la lógica de salto aquí
    }
    public void OnMove(InputValue value) //valor de entrada del movimiento del jugador (por defecto del sistema de Input de Unity)
        /*W A S D*/
    {
        move = value.Get<Vector2>();
        
    }
    public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }
}
