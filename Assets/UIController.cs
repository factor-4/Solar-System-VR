using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
  public void changeScene()
    {
        Debug.Log("Test click");
        //SceneManager.LoadScene("MarsScene");
        SceneManager.LoadScene(0);
    }
}
