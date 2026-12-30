using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
 
public class Driver : MonoBehaviour
{
 
    [SerializeField]
    float intSteer = -45;
    [SerializeField]
    float moveSpeed = 0.02f;
    [SerializeField]
    float steerSpeed = 0.2f;
    [SerializeField]
    string name = "Nigel";
    bool hasPackage;
    [SerializeField]
    float destroyDelayTimer = 0.5f;
    [SerializeField]
    AudioClip pickupSFX;
    [SerializeField]
    [Range(0,1)] float pickupSFXVolume = 0.5f;
    [SerializeField]
    TextMeshProUGUI healthText;
    [SerializeField]
    TextMeshProUGUI scoreText;
    
    [SerializeField]
    SpriteRenderer iceCreamVan;

    [SerializeField]
    AudioClip deliverySFX;

    [SerializeField]
    [Range(0,1)] float deliverySFXVolume = 0.5f;
    [SerializeField]
    int health = 100;
    [SerializeField]
    int score = 0;
    [SerializeField]
    float delay = 2f;
    float redDelay = 0f;
    bool gameOver = false;



        IEnumerator overScene()
       {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("GameOverScene");
       }

       IEnumerator redFlash()
       {
        iceCreamVan.color = Color.red;
        yield return new WaitForSeconds(0.3f);
        iceCreamVan.color = Color.white;

       }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Debug.Log("Welcome To Class" + name);
        transform.Rotate(0,0,intSteer);
    }
 
    // Update is called once per frame
    void Update()
    {
       
        float move = 0f;
        float steer = 0f;

 
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) // Up
        {
            move = 1f;
        }
        else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) // Down
        {
            move = -1f;
        }
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) // Left
        {
            steer = 1f;
        }
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) // Right
        {
            steer = -1f;
        }
 
        float moveAmount = moveSpeed * move * Time.deltaTime;
        float steerAmount = steerSpeed * steer * Time.deltaTime;
 
        transform.Rotate(0,0,steerAmount);
        transform.Translate(0,moveAmount,0);
        
        //Debug.Log("In the game");
         if (gameOver == true && health <= 0)
        {
         StartCoroutine("overScene");
        }

       healthText.text = "HEALTH: "+ health;
       scoreText.text = "SCORE: " + score;
    }
 
 
 
 
 
    void OnCollisionEnter2D(Collision2D collision)
    {
        health = health - 10;
        Debug.Log("Delivery driver collided with an object!");

        if (health <=0)
        {
            gameOver = true;
        }
        StartCoroutine("redFlash");

    }   

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Delivery driver collided with a trigger obect!");
        
        if (collision.CompareTag("Pickup") && !hasPackage)
        {
            Debug.Log("Picked up package!");
            hasPackage = true;
            Destroy(collision.gameObject, destroyDelayTimer);
            AudioSource.PlayClipAtPoint(pickupSFX,Camera.main.transform.position, pickupSFXVolume);
            //GetComponent<ParticleSystem>().Play();
        }

        else
        {
            Debug.Log("Already has another package");
        }

        if (collision.CompareTag("Monster") && hasPackage)
        {
            Debug.Log("Delivered to monster!");
            hasPackage = false;
            AudioSource.PlayClipAtPoint(deliverySFX,Camera.main.transform.position, deliverySFXVolume);
            //GetComponent<ParticleSystem>().Stop();
            score = score + 1;
        }
    }

 
}
 