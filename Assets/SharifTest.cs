using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SharifTest : MonoBehaviour
{

    string objectName;
    void Start()
    {
        // Get the name of the object this script is attached to
        objectName = gameObject.name;

        // Print the name to the console
        Debug.Log("Object Name: " + objectName);
    }
    public void ChangeScenePlanet()
    {
        Debug.Log("Test click");

        if (objectName != null)
            SceneManager.LoadScene(objectName + "Scene");
    }
}
