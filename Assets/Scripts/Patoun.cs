using System;
using UnityEngine;

public class Patoun : MonoBehaviour
{

    private Vector3 Rotation;
    private float Speed;
    public static event Action<int> onCollectPatoun;
    public static event Action<Renderer> checkColorPatoun;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Initialize rotation and speed
        Rotation = Vector3.one;
        Speed = 100f;

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Rotation * Speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Onde"))
        {
            Debug.Log("Patoun Collected");
            checkColorPatoun?.Invoke(GetComponent<Renderer>());
            onCollectPatoun?.Invoke(1);
            Destroy(gameObject);
        }
    }
}
