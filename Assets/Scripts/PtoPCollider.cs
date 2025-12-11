using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PtoPCollider : MonoBehaviour
{
  
  void OnCollisionStay2D (Collision2D col){

      if(col.gameObject.tag == "Player"){

          SceneManager.LoadScene(4);
      }
  }
}
