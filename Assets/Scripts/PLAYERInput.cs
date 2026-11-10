using UnityEngine;
using UnityEngine.InputSystem; //gestión de entrada, metodos de la libreria de unity
public class PLAYERInput : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Vector2 move;
    public float directionX;
    public float directionY;
    [SerializeField] [Range(-5f,5f)] float speed;
    Rigidbody rb;
    [SerializeField] float jumpForce = 5f;
    bool jump;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Debug.Log(rb);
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
        directionX = move.x;
        directionY = move.y; //por el movimiento del jugador como un vector BIDIMENSIONAL con x e y


        transform.Translate(directionX* speed * Time.deltaTime, 0, directionY * Time.deltaTime*speed); //Time.deltaTime tiempo entre frames, es metodo TRIDIMENSIONAL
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
