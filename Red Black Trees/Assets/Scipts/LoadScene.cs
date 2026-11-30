using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LoadScene : MonoBehaviour
{
    // this method loads a scene
    public void Load(string name)
    {
        SceneManager.LoadScene(name);
    }
}
