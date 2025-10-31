using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D Rigidbody2D;
    private float traiphai;
    public float speed = 8f;
    private float lenxuong;
    public ThanhMau thanhmau;
    public float thanhmauhientai;
    public float thanhmauToiDa = 100f;
    public TextMeshProUGUI textScore;
    public GameObject danprefap;
    public float damebonus = 1f;
    public float damehientai;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        thanhmauhientai = thanhmauToiDa;
        damehientai = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        traiphai = Input.GetAxis("Horizontal");
        Rigidbody2D.linearVelocity = new Vector2(traiphai * speed, Rigidbody2D.linearVelocity.y);

        lenxuong = Input.GetAxis("Vertical");
        Rigidbody2D.linearVelocity = new Vector2(Rigidbody2D.linearVelocity.x, lenxuong * speed);

    }
    public void TakeDame(float dame)
    {
        Debug.Log("Player take dame: " + dame);
        thanhmauhientai -= dame;
        thanhmau.capnhatthanhmau(thanhmauhientai,thanhmauToiDa);
        if (thanhmauhientai <= 0)
        {
            Destroy(gameObject);
            FindObjectOfType<GameOverMenu>().showGameOverScreen(int.Parse(textScore.text));
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("star"))
        {
            int score = int.Parse(textScore.text);
            score += 1;
            textScore.text = score.ToString();
            Dan dan = danprefap.GetComponent<Dan>();
            damehientai += damebonus;         
            Destroy(collision.gameObject);     
        }
    }

    void LateUpdate()
    {
        Vector3 currentPosition = transform.position;
        float clampedX = Mathf.Clamp(currentPosition.x, -7.5f, 7.5f);
        float clampedY = Mathf.Clamp(currentPosition.y, -4.09f, 4.5f);
        transform.position = new Vector3(clampedX, clampedY, currentPosition.z);
    }
}

