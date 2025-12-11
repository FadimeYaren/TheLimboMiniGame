using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player1Control : MonoBehaviour
{
    //Kırmızı oyuncu player1
    //saniyedeki hareket hızı
    private float movementSpeed = 5f;

    void Update()
    {
        //yatay eksenden input alırız
        float horizontalInput = Input.GetAxis("Horizontal");
        //düşey eksenden input alırız
        float verticalInput = Input.GetAxis("Vertical");

        //konumu güncelleriz
        transform.position = transform.position + new Vector3(horizontalInput * movementSpeed * Time.deltaTime, verticalInput * movementSpeed * Time.deltaTime, 0);

        //konum değişikliğini loga kaydetmek için çıktı alırız
        Debug.Log(transform.position);
    }
}

