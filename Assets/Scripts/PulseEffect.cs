using System;
using UnityEngine;

public class PulseEffect : MonoBehaviour
{
    [SerializeField]private float pulseSpeed;
    [SerializeField]private float strength;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    private void OnEnable()
    {

        //Patoun.PulseSphereOnCollect += Pulse;

    }


    private void OnDisable()
    {
        //Patoun.PulseSphereOnCollect -= Pulse;

    }

    void Pulse()
    {
       float scale =  MathF.Sin(Time.deltaTime * pulseSpeed) * strength;
        transform.localScale = new Vector3(scale, scale, scale);
        Debug.Log("Pulse Effect Triggered");
    }
}
