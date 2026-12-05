using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class reload : MonoBehaviour
{
    // Reload the current scene 
    public void ReloadLevel() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
}