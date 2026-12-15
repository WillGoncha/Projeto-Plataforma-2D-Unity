using UnityEngine;

public class Coin : MonoBehaviour
{

    private AudioSource coinSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        coinSound = GameObject.Find("CoinSound").GetComponent<AudioSource>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
            GameManeger.score += 1;
            coinSound.Play();
;        }
    }
}
