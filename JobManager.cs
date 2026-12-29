using UnityEngine;

public class JobManager : MonoBehaviour
{
    [SerializeField] private CleanableSurface targetSurface;
    [SerializeField] private int reward = 150;
    [SerializeField] private int upgradeCost = 200;

    private const string MoneyKey = "PERFECT_CLEAN_MONEY";
    public int Money { get; private set; }

    private bool paid;

    private void Start()
    {
        Money = PlayerPrefs.GetInt(MoneyKey, 500);
    }

    private void Update()
    {
        if (!paid && targetSurface != null && targetSurface.cleanProgress >= 0.99f)
        {
            paid = true;
            Money += reward;
            Save();
        }
    }

    public bool BuyUpgrade()
    {
        if (Money < upgradeCost) return false;
        Money -= upgradeCost;
        Save();
        return true;
    }

    private void Save()
    {
        PlayerPrefs.SetInt(MoneyKey, Money);
        PlayerPrefs.Save();
    }
}
