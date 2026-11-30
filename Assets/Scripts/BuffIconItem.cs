using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffIconItem : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Image durationOverlay;
    [SerializeField] private TextMeshProUGUI timerText;

    public int BuffId { get; private set; }
    private float totalDuration;

    public void Initialize(int id, Sprite icon, float duration)
    {
        BuffId = id;
        totalDuration = duration;

        if (iconImage == null)
            iconImage = GetComponent<Image>();

        if (iconImage != null && icon != null)
        {
            iconImage.sprite = icon;
            iconImage.color = Color.white;
            iconImage.enabled = true;
        }

        if (durationOverlay == null && transform.childCount > 0)
            durationOverlay = transform.GetChild(0).GetComponent<Image>();

        if (durationOverlay != null)
        {
            if (durationOverlay.sprite == null && iconImage != null)
                durationOverlay.sprite = iconImage.sprite;

            durationOverlay.color = new Color(0f, 0f, 0f, 0.65f);
            durationOverlay.type = Image.Type.Filled;
            durationOverlay.fillMethod = Image.FillMethod.Radial360;
            durationOverlay.fillOrigin = (int)Image.Origin360.Top;
            durationOverlay.fillClockwise = false;
            durationOverlay.raycastTarget = false;
            durationOverlay.fillAmount = 0f;
        }

        if (timerText == null)
            timerText = GetComponentInChildren<TextMeshProUGUI>();

        UpdateTimerText(duration);
    }

    public void UpdateDuration(float remainingDuration)
    {
        if (remainingDuration <= 0f)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        if (durationOverlay != null && totalDuration > 0f)
        {
            durationOverlay.fillAmount = 1f - Mathf.Clamp01(remainingDuration / totalDuration);
        }

        if (iconImage != null)
        {
            if (remainingDuration <= 1.5f)
            {
                float alpha = Mathf.Lerp(0.45f, 1f, Mathf.PingPong(Time.time * 6f, 1f));
                iconImage.color = new Color(1f, 1f, 1f, alpha);
            }
            else
            {
                iconImage.color = Color.white;
            }
        }

        UpdateTimerText(remainingDuration);
    }

    private void UpdateTimerText(float remaining)
    {
        if (timerText == null) return;
        timerText.text = remaining >= 10f
            ? Mathf.CeilToInt(remaining).ToString()
            : remaining.ToString("0.0");
    }
}