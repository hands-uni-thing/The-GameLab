using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class PlayerStats : MonoBehaviour
{
    // Health is initialized wit 3, decremented per hit.
    public static int health = 3;
    public static int lives = 3;
    public static int score = 0;
    public static bool hasHeart = false;

    public TextMeshProUGUI scoreUI;
    public Image healthBar;

    private float flickerTime = 0f;
    public float flickerDuration = 0.1f;

    private SpriteRenderer sr;

    public bool isImmune = false;
    private float immunityTime = 0f;
    public float immunityDuration = 1.5f;

    // Start is called before the first frame update
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }


    // Update is called once per frame
    void Update()
    {
        if (isImmune)
        {
            SpriteFlicker();
            immunityTime += Time.deltaTime; 
            // Different writing
            if(immunityTime >= immunityDuration)
            {
                isImmune = false;
                sr.enabled = true;
            }
        }

        scoreUI.text = " " + score;
    }

    void SpriteFlicker()
    {
        if (flickerTime < flickerDuration)
        {
            flickerTime = flickerTime + Time.deltaTime;
        }
        else if (flickerTime >= flickerDuration)
        {
            sr.enabled = !(sr.enabled);
            flickerTime = 0;
        }
    }

    public void TakeDamage(int damage)
    {
        if (!isImmune)
        {

            health = health - damage;
            healthBar.fillAmount = health/3f;

            if (health < 0)
                health = 0;
            if (lives > 0 && health == 0)
            {
                FindObjectOfType<LevelManager>().RespawnPlayer(); 
                // RespawnPlayer must be created in level manager script.
                health = 3; 
                healthBar.fillAmount = health/3f;

                --lives;

            }
            else if (lives == 0 && health == 0)
            {
                Debug.Log("GameOver!");
                SceneManager.LoadScene(4);
                Destroy(this.gameObject);
            }
            Debug.Log("Player Health: " + health.ToString());
            Debug.Log("Player lives: " + lives.ToString());
        }
        isImmune = true;
        immunityTime = 0f;
        
    }
}
