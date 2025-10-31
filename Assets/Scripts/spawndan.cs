using UnityEngine;

public class spawndan : MonoBehaviour
{
    public GameObject dan;
    public float timespawn ; // Time interval between spawns
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timespawn += Time.deltaTime; // Increment timer by the time elapsed since last frame
        if (timespawn >= 0.2) 
        { 
        Vector2 spawnPosition = new Vector2(transform.position.x, transform.position.y + 1f); // Position above the spawner
        Instantiate(dan, spawnPosition, Quaternion.identity); // Spawn the projectile
            timespawn = 0f;
        }                                                      
    }
}
