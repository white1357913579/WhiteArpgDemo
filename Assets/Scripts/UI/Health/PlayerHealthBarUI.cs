using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    public Image healthSlider;

    public Image delayBar;

    public TextMeshProUGUI healthText;

    public BaseAttribute playerBaseAttribute;

    public PlayerBeHited playerBeHited;

    private Coroutine delayCoroutine;

    private void Awake()
    {
        playerBeHited.UpdateHealthBar += UpdateHealth;

        delayBar = transform.GetChild(0).GetChild(0).GetComponent<Image>();

        healthSlider = transform.GetChild(0).GetChild(1).GetComponent<Image>();

        healthText = transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>();
    }



    private void Start()
    {
        healthText.text = playerBaseAttribute.currentHealth.ToString() + "/" + playerBaseAttribute.maxHealth.ToString();
    }



    private void UpdateHealth(int currentHealth, int maxHealth)
    {

        float sliderPercent = (float)currentHealth / maxHealth;

        healthText.text = currentHealth.ToString() + "/" + maxHealth.ToString();

        healthSlider.fillAmount = sliderPercent;

        if (delayCoroutine != null)
        {
            StopCoroutine(delayCoroutine);
        }
        delayCoroutine = StartCoroutine(DelayBarLerp(sliderPercent));

        IEnumerator DelayBarLerp(float targetFill)
        {
            yield return new WaitForSeconds(0.1f);

            float startFill = delayBar.fillAmount;

            for (float t = 0; t < 0.25; t += Time.deltaTime)
            {
                delayBar.fillAmount = Mathf.Lerp(startFill, targetFill, t / 0.25f);

                yield return null;
            }

            delayBar.fillAmount = targetFill;
        }
    }
}
