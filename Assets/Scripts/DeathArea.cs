using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathArea : MonoBehaviour
{

    private AudioSource deathSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        deathSound = GameObject.Find("DeathSound").GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "Player")
        {
            StartCoroutine(RestartScene());
        }

        IEnumerator RestartScene()
        {
            deathSound.Play();
            
            yield return new WaitForSeconds(3f);

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            GameManeger.score = 0;
            GameManeger.heart -= 1;
        }

        if (GameManeger.heart == 1)
        {
            SceneManager.LoadScene("Level 1");
            GameManeger.heart = 1;
            GameManeger.score = 0;
        }
    }
}
