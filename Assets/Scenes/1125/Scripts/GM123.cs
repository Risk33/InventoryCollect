using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GM123 : MonoBehaviour
{
    bool startButtonClicked = false;
    bool isPlaying = false;

    int highScore = 1000;

    public static GM123 _Inst { get; private set; }
    [SerializeField] BallPM pm;
    
    [SerializeField] CanvasGroup uiAlpha;
    [SerializeField] TextMeshProUGUI startTimer;
    private float startTimertimer = 3.5f;
    [SerializeField] TextMeshProUGUI timer;
    private float Timertimer = 0f;

    [SerializeField] GameObject inGameUI;
    [SerializeField] GameObject TitleUI;
    [SerializeField] GameObject ResultUI;
    [SerializeField] Result result;
    [SerializeField] Score score;

    [SerializeField] BoxCollider gameBorder;
    SpawnerItem spawnerItem;

    InventoryMG inventory;
    public void StartButtonClicked()
    {
        TitleUI.SetActive(false);
        startTimer.color = Color.blueViolet;
        startButtonClicked = true;
        uiAlpha.alpha = 1f;
    }

    public void GameRestart()
    {
        uiAlpha.alpha = 0f;
        spawnerItem.canSpawn = false;
        startTimer.color = Color.clear;
        startTimertimer = 3.5f;
        startButtonClicked = false;
        isPlaying = false;
        ResultUI.SetActive(false);
        TitleUI.SetActive(true);
        startTimer.color = Color.purple;
    }

    public void EndGame()
    {
        isPlaying = false;
        pm.canMove = false;
        spawnerItem.canSpawn = false;
        InventoryMG._Inst.canInteract = false;
        ResultUI.SetActive(true);
        result.ShowResult((int)Timertimer, score.curScore, highScore);
    }

    private void Awake()
    {
        if (_Inst != null && _Inst != this)
        {
            Destroy(gameObject);
            return;
        }
        _Inst = this;
        uiAlpha.alpha = 0f;
    }

    void Start()
    {
        spawnerItem = GetComponent<SpawnerItem>();
        score.highScore = highScore;
        score.curScore = 0;
        inventory = InventoryMG._Inst;
    }

    // Update is called once per frame
    void Update()
    {
        if (startButtonClicked && !isPlaying) {
            if (startTimertimer < 0f)
            {
                startButtonClicked = false;
                isPlaying = true;
                pm.canMove = true;
                spawnerItem.canSpawn = true;
                startTimer.color = Color.clear;
                InventoryMG._Inst.canInteract = true;
            }
            startTimer.text = ((int)startTimertimer).ToString();
            startTimertimer -= Time.deltaTime;
        }

        if (isPlaying) {
            PlayerHealth._Inst.isBleeding = true;
            timer.text = ((int)Timertimer).ToString();
            Timertimer += Time.deltaTime; // ??
        }
    }

    private void OnTriggerExit(UnityEngine.Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EndGame();
        }
    }
}
