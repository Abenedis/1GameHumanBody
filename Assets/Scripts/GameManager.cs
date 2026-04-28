using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject screen1;
    public GameObject screen2;
    public GameObject screen3;
    public GameObject screen4;
    public GameObject screen5;

    public GameObject object1Screen3;
    public GameObject object2Screen3;
    public GameObject object3Screen3;
    public GameObject object4Screen3;
    public GameObject object5Screen3;
    public GameObject object6Screen3;

    public void ShowScreen1()
    {
        screen1.SetActive(true);
        screen2.SetActive(false);
        screen3.SetActive(false);
        screen4.SetActive(false);
        screen5.SetActive(false);
        object1Screen3.SetActive(false);
        object2Screen3.SetActive(false);
        object3Screen3.SetActive(false);
        object4Screen3.SetActive(false);
        object5Screen3.SetActive(false);
        object6Screen3.SetActive(false);
    }

    public void ShowScreen2()
    {
        screen1.SetActive(false);
        screen2.SetActive(true);
        screen3.SetActive(false);
        screen4.SetActive(false);
        screen5.SetActive(false);
        object1Screen3.SetActive(false);
        object2Screen3.SetActive(false);
        object3Screen3.SetActive(false);
        object4Screen3.SetActive(false);
        object5Screen3.SetActive(false);
        object6Screen3.SetActive(false);
    }

    public void ShowScreen3()
    {
        screen1.SetActive(false);
        screen2.SetActive(false);
        screen3.SetActive(true);
        screen4.SetActive(false);
        object1Screen3.SetActive(true);
        object2Screen3.SetActive(true);
        object3Screen3.SetActive(true);
        object4Screen3.SetActive(true);
        object5Screen3.SetActive(true);
        object6Screen3.SetActive(true);
    }
    public void  ShowScreen4()
    {
        screen1.SetActive(false);
        screen2.SetActive(false);
        screen3.SetActive(false);
        screen4.SetActive(true);
        screen5.SetActive(false);
        object1Screen3.SetActive(false);
        object2Screen3.SetActive(false);
        object3Screen3.SetActive(false);
        object4Screen3.SetActive(false);
        object5Screen3.SetActive(false);
        object6Screen3.SetActive(false);
    }

    public void ShowScreen5()
    {
        screen1.SetActive(false);
        screen2.SetActive(false);
        screen3.SetActive(false);
        screen4.SetActive(false);
        screen5.SetActive(true);
        object1Screen3.SetActive(false);
        object2Screen3.SetActive(false);
        object3Screen3.SetActive(false);
        object4Screen3.SetActive(false);
        object5Screen3.SetActive(false);
        object6Screen3.SetActive(false);
    }

    /// <summary>Перезапуск игры: перезагружает текущую сцену.</summary>
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
