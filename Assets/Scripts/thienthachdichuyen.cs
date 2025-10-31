using UnityEngine;

public class thienthachdichuyen : MonoBehaviour
{
    public GameObject thienthach;
    public float speed = 2f;
    public ThanhMauThienThach thanhMau;
    public float thanhmauhientai;
    public float thanhmauToiDa = 100f;
    public float dame ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thanhmauhientai = thanhmauToiDa;
        thanhMau.capnhatthanhmau(thanhmauhientai, thanhmauToiDa);
    }

    // Update is called once per frame
    void Update()
    {
        thienthach.transform.Translate(Vector2.down * speed * Time.deltaTime);

        if(thienthach.transform.position.y < -6f)
        {
            Destroy(thienthach);
        }
        if (thanhmauhientai <= 0)
        {
            Destroy(thienthach);
        }
    
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(thienthach);

            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDame(dame);
            }
        }
    }
    public void TakeDame(float dame)
    {
        thanhmauhientai -= dame;
        thanhMau.capnhatthanhmau(thanhmauhientai, thanhmauToiDa);
    }
    
}

