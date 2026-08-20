using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SpinButtonAnimation : MonoBehaviour
{
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite pressedSprite;
    [SerializeField] private float pressDuration = 0.15f;

    private Image buttonImage;

    private void Awake()
    {
        buttonImage = GetComponent<Image>();
    }

    public void PlayPressAnimation()
    {
        StartCoroutine(PressAnimation());
    }

    private IEnumerator PressAnimation()
    {
        buttonImage.sprite = pressedSprite;

        yield return new WaitForSeconds(pressDuration);

        buttonImage.sprite = normalSprite;
    }
}