using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ObjectSelector : MonoBehaviour
{
    public void ChangeScenePlanet()
    {
        Debug.Log("Test click");
        //SceneManager.LoadScene("MarsScene");
        SceneManager.LoadScene(1);
    }
}
