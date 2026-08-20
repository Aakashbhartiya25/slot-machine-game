using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SlotMachineManager : MonoBehaviour
{
    [Header("Reels")]
    [SerializeField] private ReelController[] reels;

    [Header("UI")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Text balanceText;
    [SerializeField] private Text betText;
    [SerializeField] private Text winText;

    [Header("Game Settings")]
    [SerializeField] private int startingBalance = 1000;
    [SerializeField] private int betAmount = 10;

    [Header("Payouts")]
    [SerializeField] private int symbol1Multiplier = 2;
    [SerializeField] private int symbol2Multiplier = 5;
    [SerializeField] private int symbol3Multiplier = 10;
    [SerializeField] private int symbol4Multiplier = 20;

    private int balance;
    private bool isSpinning;

    private int[] currentResults;

    private void Awake()
    {
        balance = startingBalance;

        currentResults = new int[reels.Length];

        if (spinButton != null)
        {
            spinButton.onClick.AddListener(Spin);
        }

        UpdateUI();
    }

    public void Spin()
    {
        if (isSpinning)
            return;

        if (balance < betAmount)
        {
            SetWinMessage("NOT ENOUGH BALANCE");
            return;
        }

        balance -= betAmount;

        StartCoroutine(SpinAllReels());
    }

    private IEnumerator SpinAllReels()
    {
        isSpinning = true;

        if (spinButton != null)
            spinButton.interactable = false;

        // Generate all results before the animation begins.
        // This keeps RNG independent from the visual animation.
        for (int i = 0; i < reels.Length; i++)
        {
            currentResults[i] =
                Random.Range(0, 4);
        }

        // Stop each reel slightly after the previous one.
        for (int i = 0; i < reels.Length; i++)
        {
            StartCoroutine(
                reels[i].SpinToResult(currentResults[i])
            );

            yield return new WaitForSeconds(0.25f);
        }

        // Wait for the longest reel animation to finish.
        yield return new WaitForSeconds(1.5f);

        EvaluateResult();

        isSpinning = false;

        if (spinButton != null)
            spinButton.interactable = true;

        UpdateUI();
    }

    private void EvaluateResult()
    {
        if (currentResults.Length < 3)
            return;

        bool isWin =
            currentResults[0] == currentResults[1] &&
            currentResults[1] == currentResults[2];

        if (!isWin)
        {
            SetWinMessage("TRY AGAIN!");
            return;
        }

        int winningSymbol = currentResults[0];

        int multiplier = GetPayoutMultiplier(winningSymbol);

        int payout = betAmount * multiplier;

        balance += payout;

        SetWinMessage(
            $"WIN! +{payout}"
        );
    }

    private int GetPayoutMultiplier(int symbolIndex)
    {
        switch (symbolIndex)
        {
            case 0:
                return symbol1Multiplier;

            case 1:
                return symbol2Multiplier;

            case 2:
                return symbol3Multiplier;

            case 3:
                return symbol4Multiplier;

            default:
                return 1;
        }
    }

    private void UpdateUI()
    {
        if (balanceText != null)
            balanceText.text = $"BALANCE: {balance}";

        if (betText != null)
            betText.text = $"BET: {betAmount}";
    }

    private void SetWinMessage(string message)
    {
        if (winText != null)
            winText.text = message;
    }
}