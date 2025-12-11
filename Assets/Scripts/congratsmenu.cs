using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class congratsmenu : MonoBehaviour
{
   public void PlayGame(){

       SceneManager.LoadScene(3);
   }

   public void GoMainMenu(){

       SceneManager.LoadScene(0);
   }
}
