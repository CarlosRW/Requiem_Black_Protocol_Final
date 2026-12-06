using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    public GameObject panelPausa;
    public string escenaMenu = "Menu Principal";

    public static bool EnPausa = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (EnPausa) Continuar();
            else Pausar();
        }
    }

    public void Pausar()
    {
        panelPausa.SetActive(true);
        Time.timeScale = 0f;
        EnPausa = true;
    }

    public void Continuar()
    {
        panelPausa.SetActive(false);
        Time.timeScale = 1f;
        EnPausa = false;
    }
    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        EnPausa = false;
        SceneManager.LoadScene(escenaMenu);
    }
}
