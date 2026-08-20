using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    [Header("Symbols")]
    [SerializeField] private Image[] symbolImages;
    [SerializeField] private Sprite[] availableSymbols;

    [Header("Spin Settings")]
    [SerializeField] private float spinDuration = 1.2f;
    [SerializeField] private float spinSpeed = 500f;
    [SerializeField] private float symbolSpacing = 40f;

    private bool isSpinning;

    public bool IsSpinning => isSpinning;

    public IEnumerator SpinToResult(int targetSymbolIndex)
    {
        if (isSpinning)
            yield break;

        isSpinning = true;

        float elapsed = 0f;

        while (elapsed < spinDuration)
        {
            elapsed += Time.deltaTime;

            // Gradually slow down near the end.
            float progress = Mathf.Clamp01(elapsed / spinDuration);
            float speed = Mathf.Lerp(
                spinSpeed,
                80f,
                progress
            );

            MoveSymbols(speed);

            yield return null;
        }

        SetFinalResult(targetSymbolIndex);

        isSpinning = false;
    }

    private void MoveSymbols(float speed)
    {
        foreach (Image symbol in symbolImages)
        {
            RectTransform rect = symbol.rectTransform;

            // Move downward.
            rect.anchoredPosition +=
                Vector2.down * speed * Time.deltaTime;

            // When a symbol goes below the reel,
            // immediately recycle it to the top.
            if (rect.anchoredPosition.y <= -symbolSpacing)
            {
                Vector2 position = rect.anchoredPosition;
                position.y += symbolSpacing * symbolImages.Length;

                rect.anchoredPosition = position;
            }
        }
    }

    private void SetFinalResult(int targetSymbolIndex)
    {
        if (availableSymbols == null ||
            availableSymbols.Length == 0)
        {
            return;
        }

        targetSymbolIndex = Mathf.Clamp(
            targetSymbolIndex,
            0,
            availableSymbols.Length - 1
        );

        symbolImages[0].sprite =
            availableSymbols[
                (targetSymbolIndex + 1) % availableSymbols.Length
            ];

        symbolImages[1].sprite =
            availableSymbols[targetSymbolIndex];

        symbolImages[2].sprite =
            availableSymbols[
                (targetSymbolIndex - 1 + availableSymbols.Length)
                % availableSymbols.Length
            ];

        ResetSymbolPositions();
    }

    private void ResetSymbolPositions()
    {
        symbolImages[0].rectTransform.anchoredPosition =
            new Vector2(0f, symbolSpacing);

        symbolImages[1].rectTransform.anchoredPosition =
            Vector2.zero;

        symbolImages[2].rectTransform.anchoredPosition =
            new Vector2(0f, -symbolSpacing);
    }
}