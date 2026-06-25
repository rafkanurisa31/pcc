using Unity.VisualScripting;
using UnityEngine;

public class KumpulanSuara : MonoBehaviour
{
    public static KumpulanSuara insatance;

    public AudioClip[] Clip;

    public AudioSource source_sfx;

    public AudioSource source_bgm;


    private void Awake()
    {
        if (insatance == null)
        {
            insatance = this;
            DontDestroyOnLoad(this.gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Panggil_Sfx(int id)
    {
        source_sfx.PlayOneShot(Clip[id]);
    }
}
