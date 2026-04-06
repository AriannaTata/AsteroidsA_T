using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] bigAsteroids;
    public GameObject[] mediumAsteroids;
    public GameObject[] smallAsteroids;

    public Dictionary<Asteroid.Type, GameObject[]> asteroids;

    public int numInitialAsteroids = 4;
    public float spawnRadius = 3;

    private List<Score> ranking = new List<Score>();
    public int maxRankingNames = 5;
   
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI rankingText;
    public TMP_InputField nameInputField;
    public TextMeshProUGUI bestScoreText;

    public int score;
    private string playerName;
    private int bestScore;

    public int currentNumAsteroids;

    private AudioSource explosionAudio;
    public AudioClip smallExpSound;
    public AudioClip mediumExpSound;
    public AudioClip largeExpSound;

    public static GameManager Instance { get; private set; } // variabile statica cioè tutti gli oggtti che creo hanno la stessa identica variabile

   

    private void Awake()
    {
        if ( Instance != null && Instance != this ) // se la variabile non è nulla e non è instance distruggila gni volta, selo è non distruggera
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        asteroids = new Dictionary<Asteroid.Type, GameObject[]> //dizionario di elementi diversi
        {
            { Asteroid.Type.Big, bigAsteroids },
            { Asteroid.Type.Medium, mediumAsteroids },
            { Asteroid.Type.Small, smallAsteroids }
        };
    }

    private void Start()
    {
        currentNumAsteroids = 0;
        SpawnInitialAsteroids();

        LoadRanking();
        UpdateRankingUI();

        explosionAudio = GetComponent<AudioSource>();
       

        // bestScore = PlayerPrefs.GetInt("Best Score", 0);
        // string bestName = PlayerPrefs.GetString("Best Name", "None");

        // bestScoreText.text = playerName + "  " + bestScore;

    }

   
    private  void SpawnInitialAsteroids()
    {
        for (int i = 0; i < numInitialAsteroids; i ++)
        {
            float randomAngle = Random.Range(0f, 360f);
            Vector3 spawnPos = new Vector3(Mathf.Cos(randomAngle)*spawnRadius, Mathf.Sin(randomAngle)*spawnRadius, 0);
            SpawnAsteroid(spawnPos, Asteroid.Type.Big);
        }
    }
    public void SpawnAsteroid(Vector2 position, Asteroid.Type type)
    {
        GameObject asteroid = asteroids[type][Random.Range(0, asteroids[type].Length)]; // voglio un tipo di asteroide ne voglio uno a caso per la lunghezza dell'array
        Instantiate(asteroid, position, Quaternion.identity);
        currentNumAsteroids++;
    }

    public void AsteroidDestroyed()
    {
        currentNumAsteroids--;

        if (currentNumAsteroids <= 0)
        {
            SpawnInitialAsteroids();
        }
    }

    private void Update()
    {
        if(nameInputField.gameObject.activeSelf && Input.GetKeyUp(KeyCode.Return))
        {
            SaveScore();
            nameInputField.gameObject.SetActive(false);
        }
    }

    public void AddScore(Asteroid.Type type)
    {
        if (type == Asteroid.Type.Big)
        {
            explosionAudio.PlayOneShot(largeExpSound);
            score += 20;
        }
        else if (type == Asteroid.Type.Medium)
        {
            explosionAudio.PlayOneShot(mediumExpSound);
            score += 40;
        }
        else if (type == Asteroid.Type.Small)
        {
            explosionAudio.PlayOneShot(smallExpSound);
            score += 100;
        }

            UpdateScore();
    }

    public void AddUfoScore()
    {
        score += 200;
        UpdateScore();
    }

    public void UpdateScore()
    {
        scoreText.SetText("SCORE " + score);
        finalScoreText.text = scoreText.text;
    }
    public void ResetScore()
    {
        score = 0;
        UpdateScore();
    }

    public void ResetAsteroids()
    {
        GameObject[] asteroidsInScene = GameObject.FindGameObjectsWithTag("Asteroid");

        foreach (GameObject asteroid in asteroidsInScene)
        {
            Destroy(asteroid);
        }

        currentNumAsteroids = 0;
        SpawnInitialAsteroids();
    }

    public void PlayerDeath()
    {
        finalScoreText.text = "Score " + score;
        nameInputField.text = "";
        nameInputField.gameObject.SetActive(true);
        nameInputField.Select(); nameInputField.ActivateInputField();

    }

    public void SaveScore()
    {
        playerName = nameInputField.text;

        ranking.Add(new Score(playerName, score));
        ranking.Sort((a, b) => b.score.CompareTo(a.score));

        if(ranking.Count > maxRankingNames)
        {
            ranking.RemoveRange(maxRankingNames, ranking.Count - maxRankingNames);
        }
        SaveRanking();
        UpdateRankingUI();

        nameInputField.gameObject.SetActive(false);

        

        /*if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt("Best Score", bestScore);
            PlayerPrefs.SetString("Best Name", playerName);
            PlayerPrefs.Save();
        }
        bestScoreText.text =  playerName + "  " + bestScore;*/
    }

    private void SaveRanking()
    {
        for (int i = 0; i < ranking.Count; i++)
        {
            PlayerPrefs.SetString("Ranking_" + i + "_Name", ranking[i].name);
            PlayerPrefs.SetInt("Ranking_" + i + "_Score", ranking[i].score);
        }
        PlayerPrefs.SetInt("Ranking_Count", ranking.Count);
        PlayerPrefs.Save();
    }

    private void LoadRanking()
    {
        ranking.Clear();
        int count = PlayerPrefs.GetInt("Ranking_Count", 0);

        for (int i = 0; i < count; i++)
        {
            string name = PlayerPrefs.GetString("Ranking_" + i + "_Name", "None");
            int score = PlayerPrefs.GetInt("Ranking_" + i + "_Score", 0);

            ranking.Add(new Score(name, score));
        }
    }

    private void UpdateRankingUI()
    {
        rankingText.text = "";
        for (int i = 0; i< ranking.Count; i++)
        {
            string line = (i + 1) + ". " + ranking[i].name + " " + ranking[i].score; 
            rankingText.text += line + "\n";
        }
    }

    public void ResetUI()
    { 
        nameInputField.text = "";
        nameInputField.gameObject.SetActive(false);
       
    }

    public void ClearScene()
    {
        GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");
        foreach(GameObject bullet in bullets)
        {
           Destroy(bullet);
        }
        GameObject[] asteroidsInScene = GameObject.FindGameObjectsWithTag("Asteroid");
        foreach (GameObject asteroid in asteroidsInScene)
        {
            Destroy(asteroid);
        }
    }

    public void RestartGame()
    {
        ResetScore();
        ClearScene();
        currentNumAsteroids = 0;
        SpawnInitialAsteroids();
    }
    public void Quit()
    {
        Application.Quit();
    }
}
