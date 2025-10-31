using UnityEngine;

public class spawnthienthach : MonoBehaviour
{
    public GameObject[] gameObjects; // Array of GameObjects to spawn
    public float spawnInterval = 2f; // Time interval between spawns
    private float timer; // Timer to track time since last spawn
    public GameObject thienthachsieubu;
    private bool timestop = false;
    private float i;
    void Awake()
    {
        timer = spawnInterval; // Initialize timer to spawn immediately
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime; // Increment timer by the time elapsed since last frame
        i += Time.deltaTime;
        if (timer >= spawnInterval && timestop==false) // Check if it's time to spawn a new GameObject
        {         
            int randomIndex = Random.Range(0, gameObjects.Length); // Get a random index
            Vector2 spawnPosition = new Vector2(Random.Range(-6f, 6f), transform.position.y); // Random x position within a range, y position is fixed
            transform.position = spawnPosition; // Update spawner's position
            GameObject newobject =  Instantiate (gameObjects[randomIndex], transform.position, Quaternion.identity); // Spawn the GameObject at the spawner's position
            timer = 0f; // Reset the timer
            Vector2 pos = new Vector2(0f, transform.position.y);
            if (i >= 40)
                {
                    Instantiate(thienthachsieubu, pos, Quaternion.identity);
                    timestop = true;  
                i=0;
            }
            
        }   
        
    }
    public void Resumetime()
    {
        timestop = false;
    }
}
