using UnityEngine;
using UnityEngine.UI;

public class PlayerControl : MonoBehaviour
{
    public GameObject GameManagerGO;
    public GameObject PlayerBulletGo;
    public GameObject bulletPosition01;
    public GameObject bulletPosition02;
    public GameObject ExplosionGO;
    public float speed = 5f;
    public Text LivesUIText;
    const int MaxLives = 3;
    int lives;
    public void Init()
    {
        lives = MaxLives;

        //update the lives UI text
        LivesUIText.text = lives.ToString();

        transform.position = new Vector2 (0, 0);

        //set this player game object to active
        gameObject.SetActive(true);
    }
    void Start()
    {
        
    }
    void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            GetComponent<AudioSource>().Play();
            // Instantiate the first bullet
            GameObject bullet01 = (GameObject)Instantiate(PlayerBulletGo);
            bullet01.transform.position = bulletPosition01.transform.position; // Set the bullet initial position
                                                                               // Instantiate the second bullet
            GameObject bullet02 = (GameObject)Instantiate(PlayerBulletGo);
            bullet02.transform.position = bulletPosition02.transform.position; // Set the bullet initial position
        }
        float x = Input.GetAxisRaw("Horizontal"); // the value will be -1, 0, or 1 (for left, no input, and right)
        float y = Input.GetAxisRaw("Vertical");   // the value will be -1, 0, or 1 (for down, no input, and up)

        // now based on the input we compute a direction vector, and we normalize it to get a unit vector
        Vector2 direction = new Vector2(x, y).normalized;

        // now we call the function that computes and sets the player's position
        Move(direction);
    }
    void Move (Vector2 direction)
    {
        // Find the screen limits to the player's movement (left, right, top, and bottom edges of the screen)
        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0)); // this is the bottom-left point (corner) of the screen
        Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2(1, 1)); // this is the top-right point (corner) of the screen
        max.x = max.x - 0.225f; // subtract the player sprite half width
        min.x = min.x + 0.225f; // add the player sprite half width
        max.y = max.y - 0.285f; // subtract the player sprite half height
        min.y = min.y + 0.285f; // add the player sprite half height
        // Get the player's current position
        Vector2 pos = transform.position;
        // Calculate the new position
        pos += direction * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, min.x, max.x);
        pos.y = Mathf.Clamp(pos.y, min.y, max.y);
        transform.position = pos;
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        //Detect collision of the player ship with an enemy ship, or with an enemy bullet
        if ((col.tag == "EnemyShipTag") || (col.tag == "EnemyBulletTag"))
        {
            PlayExplosion();

            lives--;
            LivesUIText.text = lives.ToString();
            if (lives == 0)
            {
                GameManagerGO.GetComponent<GameManager>().SetGameManagerState(GameManager.GameManagerState.GameOver);
                gameObject.SetActive(false);
            }
        }
    }
    //Function to instantiate an explosion
    void PlayExplosion()
    {
        GameObject explosion = (GameObject)Instantiate(ExplosionGO);
        //set the position of the explosion
        explosion.transform.position = transform.position;
    }
}
