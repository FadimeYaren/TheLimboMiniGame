using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class P1Collider : MonoBehaviour
{
    void OnCollisionStay2D (Collision2D col){
        if(col.gameObject.tag == "BlackMatter"){
            //Application.LoadLevel (Application.loadedLevel);
            SceneManager.LoadScene(2);

        }
    }

}
