using UnityEngine;

public class Controller : MonoBehaviour
{
    // Rigidbody2D = Eklenen nesneye fizik kazandýrýyor (örneðin yer çekiminden etkileniyor)
    //Box Collider2D = Objelerin birbiriyle temasýný saðlýyor
        
    /*[SerializeField] private float jumpSpeed = 5f; // SerializeField ile private deðiþkenleri Unity Editor'da görünür yapýyoruz*/

    /*awake: oyun baþlamadan önce çalýþan fonksiyon*/
    void Awake()
    {
        Debug.Log("awake");
    }

    /*start: oyun baþlarken 1 kere çalýþýr*/
    void Start()
    {
        Debug.Log("start");
    }

    /*upsate: her frame de çalýþtýrýr*/
    void Update()
    {
        Debug.Log("update");
    }
    /*fixUpdate: daha hýzlý çalýþan pc deki frame hzýný düþürerek fixliyo*/
    void FixedUpdate()
    {
        Debug.Log("fixedUpdate");
    }
    /*lateUpdate: kamera için kullanýlýyor normal update den daha geç çalýþýyor*/
    void LateUpdate()
    {
        Debug.Log("lateUpdate");
    }

}
