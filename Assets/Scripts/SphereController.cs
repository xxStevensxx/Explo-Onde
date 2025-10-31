using UnityEngine;

public class SphereController : MonoBehaviour
{

    [SerializeField]private float Speed;
    [SerializeField]private float MaxSpeed;
    //[SerializeField]private float HorizontalSpeed;
    [SerializeField]private float VerticalSpeed;
    [SerializeField]private float Friction;
    [SerializeField]private float MaxHeight;
    [SerializeField]private float MinHeight;
    [SerializeField]private float MaxWidth;
    [SerializeField]private float MinWidth;

    private float CurrentSpeed;

    //Color change variables
    private Renderer sphereRenderer;
    public Color[] Colors = {Color.red, Color.green, Color.blue};
    public int colorIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sphereRenderer = GetComponentInChildren<Renderer>();
        int rnd = Random.Range(0, Colors.Length);
        colorIndex = rnd;
        sphereRenderer.material.color = Colors[rnd];
    }

    // Update is called once per frame
    void Update()
    {
        //Input
        //float HorizontalInput = Input.GetAxis("Horizontal") * HorizontalSpeed * Time.deltaTime;
        float VerticalInput = Input.GetAxis("Vertical") * VerticalSpeed * Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.A))
        {
            ChangeColor();
        }

        //Smoothness of movement
        //transform.position += transform.right * HorizontalInput;
        transform.position += transform.up * VerticalInput;

        //Movement
        CurrentSpeed += Speed * Time.deltaTime;
            transform.position += transform.forward * CurrentSpeed;

        //Friction
        if (VerticalInput == 0 && transform.position.y > MinHeight)
        {
            transform.position -= Friction * transform.up * Time.deltaTime;
        }

        //Limite de vitesse
        if (CurrentSpeed >= MaxSpeed) 
        {
            CurrentSpeed = MaxSpeed;
        }

        //Gestion des limites
        if (transform.position.y > MaxHeight)
        {
            transform.position = new Vector3(transform.position.x, MaxHeight, transform.position.z);
        }

        if (transform.position.y <= MinHeight)
        {
            transform.position = new Vector3(transform.position.x, MinHeight, transform.position.z);
        }

        if (transform.position.x > MaxWidth)
        {
            transform.position = new Vector3(MaxWidth, transform.position.y, transform.position.z);
        }

        if (transform.position.x < MinWidth)
        {
            transform.position = new Vector3(MinWidth, transform.position.y, transform.position.z);
        }

    }

    //Change the color of the sphere
    private void ChangeColor()
    {
        colorIndex++;

        if (colorIndex > Colors.Length -1)
        {
            colorIndex = 0;
        }

        sphereRenderer.material.color = Colors[colorIndex];

    }
}
