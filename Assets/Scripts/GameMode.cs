using NUnit.Framework;
using System;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameMode : MonoBehaviour
{
    [SerializeField]private PatounSpawner patounSpawner;
    [SerializeField]private BeatsSpawner beatsSpawner;
    [SerializeField]private GameObject[] ElectronicBoardPrefab;
    [SerializeField]private GameObject[] ElectronicBoardOnScene;
    [SerializeField]private TextMeshProUGUI ScoreText;
    [SerializeField]private int MaxLine;



    private float ElectronicBoardSizeZ;
    private float ElectronicBoardSizeX;
    private GameObject Onde;
    private Renderer OndeRenderer;

    private GameObject[] Lines;
    private bool[] LineIsActive;

    public static GameMode Instance;

    private int score = 0;
   
    private void Awake()
    {
        //Singleton Pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else 
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Initialize Lines
        LineIsActive = new bool[MaxLine];
        Lines = new GameObject[MaxLine];

        LineIsActive[0] = true;

        //Instantiate Electronic Boards
        ElectronicBoardOnScene = new GameObject[ElectronicBoardPrefab.Length];

        //Get Onde Renderer
        Onde = GameObject.Find("Onde");
        OndeRenderer = Onde.GetComponentInChildren<Renderer>();

        InitializeEBoard();


    }

    // Update is called once per frame
    void Update()
    {

        RecycleEBoards();
        ActiveNewLine();

    }

    private void OnEnable() 
    {
        Patoun.onCollectPatoun += AddScore;
        Patoun.checkColorPatoun += CheckColorColision;
    }

    private void OnDisable() 
    {
        Patoun.onCollectPatoun -= AddScore;
        Patoun.checkColorPatoun -= CheckColorColision;
    }

    public void AddScore(int value)
    {
        Debug.Log("Score Added: " + value);
        score += value;
        if(ScoreText != null)
        {
            ScoreText.text = "Score: " + score;
        }
    }


    void RecycleEBoards()
    {
        //Recycle Electronic Boards
        for (int line = 0; line < Lines.Length; line++)
        {
            //Skip inactive lines
            if (!LineIsActive[line] || Lines[line] == null) continue;

            //Recycle Electronic Boards
            for (int child = Lines[line].transform.childCount - 1; child >= 0; child--)
            {
                GameObject EBoard = Lines[line].transform.GetChild(child).gameObject;

                //Check if electronic board is behind the onde
                if (EBoard.transform.position.z + ElectronicBoardSizeZ / 2 < Onde.transform.position.z)
                {
                    //Stock current z position
                    float z = EBoard.transform.position.z;
                    Destroy(EBoard);

                    int rnd = UnityEngine.Random.Range(0, ElectronicBoardPrefab.Length);

                    //Determine number of electronic boards currently on scene
                    int NbOfEboard = ElectronicBoardOnScene.Length;

                    //Instantiate a new random electronic board
                    GameObject newBoard = Instantiate(ElectronicBoardPrefab[rnd]);

                    //Set the new board as child of the line
                    newBoard.transform.SetParent(Lines[line].transform, false);

                    //Position the new electronic board at the end of the last one
                    newBoard.transform.position = new Vector3(ElectronicBoardSizeX * child, 0.0f, z + ElectronicBoardSizeZ * NbOfEboard);

                    ElectronicBoardOnScene[child] = newBoard;
                }
            }
        }
    }

    void InitializeEBoard() 
    {
        //Randomly select and instantiate electronic boards
        for (int i = 0; i < ElectronicBoardPrefab.Length; i++)
        {
            int rnd = UnityEngine.Random.Range(0, ElectronicBoardPrefab.Length);
            ElectronicBoardOnScene[i] = Instantiate(ElectronicBoardPrefab[rnd]);
        }

        //Get Electronic Board Size
        ElectronicBoardSizeZ = ElectronicBoardOnScene[0].transform.Find("Board").GetComponent<Renderer>().bounds.size.z;
        ElectronicBoardSizeX = ElectronicBoardOnScene[0].transform.Find("Board").GetComponent<Renderer>().bounds.size.x;

        float z = Onde.transform.position.z + ElectronicBoardSizeZ / 2 - 2.0f;

        //Create Lines GameObjects
        for (int i = 0; i < MaxLine; i++)
        {
            Lines[i] = new GameObject("Line_" + i);
            Lines[i].transform.position = new Vector3(ElectronicBoardSizeX * i, 0.0f, z);
        }


        for (int line = 0; line < Lines.Length; line++)
        {
            //Activate Lines
            if (LineIsActive[line])
            {
                //Position Electronic Boards
                foreach (var EBoard in ElectronicBoardOnScene)
                {
                    EBoard.transform.SetParent(Lines[line].transform, false);
                    EBoard.transform.position = new Vector3(ElectronicBoardSizeX * line, 0.0f, z);
                    z += ElectronicBoardSizeZ;
                }

            }

        }
    }


    // Activate a new line in the game
   void ActiveNewLine()
    {

        for (int line = 0; line < MaxLine; line++)
        {
            if (LineIsActive[line]) continue;

            if (score > 5)
            {
                float z = Onde.transform.position.z + ElectronicBoardSizeZ / 2 - 2.0f;

                LineIsActive[line] = true;
                Lines[line].transform.position = new Vector3(ElectronicBoardSizeX * line, 0.0f, z);              

                for (int eBoard = 0; eBoard < ElectronicBoardPrefab.Length; eBoard++)
                {
                    int rnd = UnityEngine.Random.Range(0, ElectronicBoardPrefab.Length);
                    GameObject EBoard = Instantiate(ElectronicBoardPrefab[rnd]);
                    EBoard.transform.SetParent(Lines[line].transform, false);
                    EBoard.transform.localPosition = new Vector3(ElectronicBoardSizeX * line, 0.0f, z + eBoard * ElectronicBoardSizeZ);
                }

                break;
            }

        }
    }

    void CheckColorColision(Renderer RPatoun)
    {
        if (OndeRenderer.material.color != RPatoun.material.color)
        {
            Debug.Log("Game Over - Color Mismatch");
            StopGame();
        }

    }

    void StopGame()
    {
        SceneManager.LoadScene("GameOver");
    }
}
