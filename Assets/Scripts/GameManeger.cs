using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManeger : MonoBehaviour
{

    public static int score;
    public static int heart = 3;
    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI heartText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        DontDestroyOnLoad(gameObject);

    }

    // Update is called once per frame
    void Update()
    {
     
        scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
        scoreText.text = score.ToString();

        heartText = GameObject.Find("HeartText").GetComponent<TextMeshProUGUI>();
        heartText.text = heart.ToString();

    }
}
