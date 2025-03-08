using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoginUI : MonoBehaviour
{
    public void StatGameBtn()
    {
        SceneManager.LoadScene("Main");
    }
    public void QuitGameBtn()
    { 
        Application.Quit();
    }
}
