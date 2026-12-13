using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [SerializeField] private TMP_Text reputationText; 
    [SerializeField] private TMP_Text moneyText; 

    public int Reputation;
    public int Money;

    private void Awake()
    {
        Instance = this;
    }

    public void RefreshUI()
    {
        reputationText.text = Reputation.ToString();
        moneyText.text = Money.ToString();
    }
}
