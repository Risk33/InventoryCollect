using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public bool isBleeding = false;

    public float bleedInterval = 1f;
    float timer = 1f;

    int maxHealth = 10;
    private int curHp = 10;
    public int CurHp { get { return curHp; } }
    
    public static PlayerHealth _Inst { get; private set; }

    [SerializeField] RectMask2D hpMask;
    private void Awake()
    {
        if (_Inst != null && _Inst != this)
        {
            Destroy(gameObject);
            return;
        }
        _Inst = this;
    }

    private void Start()
    {
        if(hpMask == null)
            hpMask = GetComponent<RectMask2D>();
    }

    public void LoseHP()
    {
        curHp -= 1;

        Debug.Log(curHp);
        SyncWithUI();
    }

    public void AddHP(int value = 1)
    {
        curHp += value;

        curHp = Mathf.Min(maxHealth, curHp);
        SyncWithUI();
    }

    public void ResetHP()
    {
        isBleeding = false;
        curHp = 10;

        SyncWithUI();
    }
    // Update is called once per frame
    void Update()
    {
        if (isBleeding) {
            timer -= Time.deltaTime;

            if(timer < 0)
            {
                LoseHP();

                timer = bleedInterval;
            }
        }

        if (curHp < 0)
        {
            isBleeding = false;

            GM123._Inst.EndGame();
        }
    }

    public void SyncWithUI()
    {
        if ((500 - hpMask.padding.z)/50 != curHp) {
            hpMask.padding = new Vector4(0, 0, 500 - (curHp * 50), 0);
        }
    }
}
