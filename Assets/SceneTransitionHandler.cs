using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionHandler : MonoBehaviour
{
    string objectName;
    void Start()
    {
        // Get the name of the object this script is attached to
        objectName = gameObject.name;

        // Print the name to the console
        Debug.Log("Object Name: " + objectName);
    }
    public void LoadScene2()
    {
        // Load Scene 2
        if(objectName!=null)
        SceneManager.LoadScene(objectName+"Scene");
    }
}
