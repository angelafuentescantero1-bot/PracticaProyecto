using UnityEngine; //using == include

public class Mover : MonoBehaviour //IMPORTANTE LO DE MONOBEHAVIOUR
{
    Rigidbody myRigidBody;
    MeshRenderer myMeshRenderer;

    float tiempo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() //SE EJECUTA UNA VEZ COMO EL CONSTRUCTOR
    {
        tiempo = Time.time;
        myRigidBody = GetComponent<Rigidbody>();
        myMeshRenderer = GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()//todos los objetos, lo que quiero que pase constantemente
    {       
        if (Time.time - tiempo > 3)
        {
            myRigidBody.useGravity = true;
            //myMeshRenderer.enable = true;
        }
    }
}

//NO SABEMOS DONDE ESTA EL MAIN ESTA ESCONDIDO EN UNITY
/*Clase estaticas Time que pertenece a la libreria unity
TODOS LOS NUMEROS SON FLOAT*/
