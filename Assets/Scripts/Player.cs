using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float velocidade;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        //this.transform.position += new Vector3( velocidade * SistemaInput.instance.EixoHorizontal * Time.deltaTime
        //    ,0,0) ;
        //Movimento horizontal da personagem
        float horizontal = SistemaInput.instance.EixoHorizontal;
        Vector3 movimento = new Vector3(horizontal * velocidade * Time.deltaTime,0,0);
        transform.position += movimento;

        //TODO: Saltar

    }
}
