using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public int highScore = 1000;

    public int curScore = 0;
    [SerializeField] TextPool textPool;
    [SerializeField] TextMeshProUGUI score;
    [SerializeField] TextMeshProUGUI highScoretext;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        highScoretext.text = this.highScore.ToString();
    }

    public void AddScore(int score, string reason)
    {
        curScore += score;
        textPool.Push(reason + " +" + score.ToString());
        UIUpdate();
    }

    
    void UIUpdate()
    {
        score.text = curScore.ToString();
    }
}
