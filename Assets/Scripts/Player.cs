using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float velocidade;  //velocidade com o player se move
    public float forca_salto;   //altura/força do salto do player
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody2D>();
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
        if (SistemaInput.instance.Saltou)
        {
            rb.AddForce(Vector2.up * forca_salto);
        }
        //TODO: Verificar se o player está no chão
        
        //TODO: altura do salto em função do tempo que carregou
    }
}
