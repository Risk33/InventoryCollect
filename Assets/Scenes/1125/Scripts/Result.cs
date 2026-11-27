using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Result : MonoBehaviour
{
    [SerializeField] CanvasGroup ResultUI;
    [SerializeField] TextMeshProUGUI time;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI highScore;
    public void ShowResult(int time, int score, int highScore)
    {
        this.time.text = TimeSplice(time);
        scoreText.text = score.ToString();
        this.highScore.text = highScore.ToString();
    }

    private string TimeSplice(int time)
    {
        int hour, min, sec;

        sec = time % 60;
        min = (time / 60) % 60;
        hour = min / 60;

        string s, m, h;

        if (sec < 10)
            s = "0" + sec;
        else s = sec.ToString();

        if (min < 10) 
            m = "0" + min;
        else
            m = min.ToString();
        
        if (hour < 10)
            h = "0" + hour;
        else
            h = hour.ToString();

                return h + ":" + m + ":" + s;
    }


    public void ReStartButton()
    {
        GM123._Inst.GameRestart();
        PlayerHealth._Inst.ResetHP();
        SceneManager.LoadScene("CraftInventory");
    }

    public void ExitButton()
    {
        Application.Quit();
        
    }
}
