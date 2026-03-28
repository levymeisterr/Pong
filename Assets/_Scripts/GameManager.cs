using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    [Header("Players:")]
    public GameObject playerOne;
    public GameObject playerTwo;
    [Header("Player score counters:")]
    public TMP_Text playerOneScoreText;
    public TMP_Text playerTwoScoreText;
    [Header("Ball:")]
    public GameObject ball;

    private int gameManagerPlayerOneScore=0;
    private int gameManagerPlayerTwoScore = 0;
    private Vector2 playerOneStartPos;
    private Vector2 playerTwoStartPos;
    private Vector2 ballStartPos;

    public static int playerOneScore
    {
        get
        {
            return Instance.gameManagerPlayerOneScore;
        }
        set
        {
            Instance.gameManagerPlayerOneScore = value;
        }
    }
    public static int playerTwoScore
    {
        get
        {
            return Instance.gameManagerPlayerTwoScore;
        }
        set
        {
            Instance.gameManagerPlayerTwoScore = value;
        }
    }


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            DestroyImmediate(this);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        playerOneStartPos = playerOne.transform.position;
        playerTwoStartPos = playerTwo.transform.position;
        ballStartPos = ball.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        ResetGame();
    }

    public void AddPlayerOneScore()
    {
        if (playerOne == null) 
        {
            Debug.LogWarning("Nincs kivalasztva elso szamu jatekkos");
        }
        else
        {
            playerOneScore++;
            playerOneScoreText.text = playerOneScore.ToString();
        }
    }
    
    public void AddPlayerTwoScore()
    {
        if (playerTwo == null)
        {
            Debug.LogWarning("Nincs kivalasztva masodik szamu jatekkos");
        }
        else
        {
            playerTwoScore++;
            playerTwoScoreText.text = playerTwoScore.ToString();
        }
    }

    void ResetScore()
    {
        playerOneScore = 0;
        playerTwoScore = 0;
        playerOneScoreText.text = playerOneScore.ToString();
        playerTwoScoreText.text = playerTwoScore.ToString();

    }

    public void ResetGame()
    {
        if (Input.GetKey(KeyCode.R))
        {
            ball.transform.position = ballStartPos;
            playerOne.transform.position = playerOneStartPos;
            playerTwo.transform.position = playerTwoStartPos;
            ResetScore();
            Debug.Log("Game reset!");
        }
    }
    
}
