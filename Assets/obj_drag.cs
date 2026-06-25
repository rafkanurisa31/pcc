using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.Assertions.Must;

public class obj_drag : MonoBehaviour
{
    [HideInInspector]public Vector2 SavePosisi;
    [HideInInspector]public bool IsDiAtasObj;

    Transform SaveObj;

    public int ID;
    public Text Teks;

    [Space]

    public UnityEvent OnDragBenar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SavePosisi = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnMouseDown()
    {
        KumpulanSuara.insatance.Panggil_Sfx(0);
    }

    private void OnMouseUp()
    {
        if (IsDiAtasObj && SaveObj != null)
        {
            int ID_TempatDrop = SaveObj.GetComponent<Tempat_Drop>().ID;

            // kalau cocok
            if (ID == ID_TempatDrop)
            {
                transform.SetParent(SaveObj);
                transform.localPosition = Vector3.zero;

                SaveObj.GetComponent<SpriteRenderer>().enabled = false;

                SaveObj.GetComponent<Rigidbody2D>().simulated = false;
                SaveObj.GetComponent<BoxCollider2D>().enabled = false;

                gameObject.GetComponent<BoxCollider2D>().enabled = false;

                OnDragBenar.Invoke();

                //ini jika sukses
                GameSystem.instance.DataSaatIni++;
                Data.DataScore += 100;

                KumpulanSuara.insatance.Panggil_Sfx(1);

            }
            else
            {
                transform.position = SavePosisi;
                transform.SetParent(null);

                //jika salah
                Data.DataDarah--;
                KumpulanSuara.insatance.Panggil_Sfx(2);
            }
        }
        else
        {
            transform.position = SavePosisi;
            transform.SetParent(null);

            //jika tempatnya tidak ada
        }
    }

    public void OnTriggerExit2D(Collider2D trig)
    {
        if (trig.gameObject.CompareTag("Drop"))
        {
            IsDiAtasObj = false;
            SaveObj = null;  // tambah ini juga
        }
    }

    private void OnMouseDrag()
    {
        if(!GameSystem.instance.GameSelesai)
        {
            Vector2 Pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = Pos;
        }
        
    }

    public void OnTriggerStay2D(Collider2D trig)
    {
        if (trig.gameObject.CompareTag("Drop"))
        {
            IsDiAtasObj = true;
            SaveObj = trig.gameObject.transform;
        }
    }

    

    private void OnTriggerEnter2D(Collider2D trig)
    {
        if (trig.CompareTag("Drop"))
        {
            IsDiAtasObj = true;
            SaveObj = trig.transform;
        }
    }
}
