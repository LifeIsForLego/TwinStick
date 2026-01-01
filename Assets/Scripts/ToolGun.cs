using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToolGun : MonoBehaviour
{
    public Button barrelButton, portalButton;
    public GameObject barrel;
    public GameObject portal;

    public GameObject toolUI;

    void Start()
    {
        //Calls corresponding method when you click the Button
        barrelButton.onClick.AddListener(spawnOilBarrel);
        portalButton.onClick.AddListener(spawnPortal);
    }

    private void Update()
    {
        if(GameManager.instance.gamemode == 2)
            toolUI.SetActive(true);//when paused iopens ability menu
        else
            toolUI.SetActive(false);
    }

    void spawnOilBarrel()
    {
        Instantiate(barrel, transform.position, Quaternion.identity);
    }

    void spawnPortal()
    {
        Instantiate(portal, transform.position, Quaternion.identity);
    }
}
