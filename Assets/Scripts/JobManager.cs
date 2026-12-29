
using UnityEngine;

public class JobManager : MonoBehaviour
{
    [Header("Job")]
    [SerializeField] private CleanableSurface targetSurface;
    [SerializeField] private int reward = 150;

    [Header("Equipment")]
    [SerializeField] private int upgradeCost = 200;

    private const string MoneyKey = "PERFECT_CLEAN_MONEY";
    private const string UpgradeKey = "PERFECT_CLEAN_UPGRADE";

    public int Money { get; private set; }
    public int UpgradeLevel { get; private set; }

    public float UpgradeMultiplier =>
        1f + UpgradeLevel * 0.25f;

    private bool paid;

    private void Start()
    {
        Money = PlayerPrefs.GetInt(MoneyKey, 500);
        UpgradeLevel = PlayerPrefs.GetInt(UpgradeKey, 0);
    }

    private void Update()
    {
        if (paid || targetSurface == null)
            return;

        if (targetSurface.cleanProgress >= 0.99f)
        {
            paid = true;
            Money += reward;
            Save();

            Debug.Log("Заказ выполнен! Получено: " + reward);
        }
    }

    public bool BuyUpgrade()
    {
        if (Money < upgradeCost)
            return false;

        Money -= upgradeCost;
        UpgradeLevel++;

        Save();
        return true;
    }

    public void StartNewJob(CleanableSurface newSurface)
    {
        if (newSurface == null)
            return;

        targetSurface = newSurface;
        targetSurface.ResetSurface();
        paid = false;
    }

    private void Save()
    {
        PlayerPrefs.SetInt(MoneyKey, Money);
        PlayerPrefs.SetInt(UpgradeKey, UpgradeLevel);
        PlayerPrefs.Save();
    }
}
