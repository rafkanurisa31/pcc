using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_Control : MonoBehaviour
{
    public bool IsTransisi, IsTidakPerlu;
    private string SaveNamaScene;
    private bool isReadyToLoad = false; // ← guard flag

    private void Awake()
    {
        if (IsTransisi && IsTidakPerlu)
        {
            gameObject.SetActive(false);
        }
    }


    public void btn_suara(int id)
    {
        KumpulanSuara.insatance.Panggil_Sfx(id);
    }

    public void Btn_Pindah(string nama)
    {
        if (string.IsNullOrEmpty(nama))
        {
            Debug.LogError("Nama scene kosong! Cek parameter di Button onClick.");
            return;
        }
        this.gameObject.SetActive(true);
        SaveNamaScene = nama;
        isReadyToLoad = true; // ← set true sebelum animasi
        GetComponent<Animator>().Play("end");
    }

    public void Btn_Restart()
    {
        SaveNamaScene = SceneManager.GetActiveScene().name;
        isReadyToLoad = true; // ← set true sebelum animasi
        GetComponent<Animator>().Play("end");
    }

    public void pindah()
    {
        if (!isReadyToLoad || string.IsNullOrEmpty(SaveNamaScene))
        {
            Debug.LogError("pindah() dipanggil sebelum Btn_Pindah/Btn_Restart! Cek Animator event.");
            return;
        }
        isReadyToLoad = false;
        SceneManager.LoadScene(SaveNamaScene);
    }

    public void Btn_KeluarGame()
    {
        Application.Quit();
    }
}