using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public GameObject HealthUIPrefab;

    public Image HealthSlider;

    public Transform cam;

    public Transform HealthSliderPoint;

    Transform UIbar;

    public TextMeshProUGUI healthText;

    CombatControllerBase CombatController;

    public Image delayBar;

    private Coroutine delayCoroutine;

    public BaseAttribute baseAttribute;
    private void Awake()
    {
        CombatController = GetComponent<CombatControllerBase>();

        CombatController.UpdateHealthBarOnAttack += UpdateHealthBar;

        CombatController.DestroyHealthBarOnAttack += DestroyHealthBar;
    }

    

    private void OnEnable()
    {
        cam = Camera.main.transform;

        foreach(Canvas canvas in FindObjectsOfType<Canvas>())
        {
            if(canvas.renderMode == RenderMode.WorldSpace)
            {
                UIbar = Instantiate(HealthUIPrefab, canvas.transform).transform;

                delayBar = UIbar.GetChild(0).GetComponent<Image>();

                HealthSlider = UIbar.GetChild(1).GetComponent<Image>();

                healthText = UIbar.GetChild(2).GetComponent<TextMeshProUGUI>(); 
            }
        }
    }

    private void Start()
    {
        healthText.text = baseAttribute.currentHealth.ToString() + "/" + baseAttribute.maxHealth.ToString();
    }


    private void LateUpdate()
    {
        if(UIbar != null)
        {
            UIbar.position = HealthSliderPoint.position;

            UIbar.forward = -cam.forward;
        }
    }

   

    private void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        UIbar.gameObject.SetActive(true);

        float sliderPercent = (float)currentHealth / maxHealth;

        healthText.text = currentHealth.ToString() + "/" + maxHealth.ToString();

        HealthSlider.fillAmount = sliderPercent;

        if(delayCoroutine != null)
        {
            StopCoroutine(delayCoroutine);
        }
        delayCoroutine = StartCoroutine(DelayBarLerp(sliderPercent));
    }

    private void DestroyHealthBar(int currentHealth)
    {
        if (currentHealth <= 0)
        {
            Destroy(UIbar.gameObject);
        }
    }

    IEnumerator DelayBarLerp(float targetFill)
    {
        yield return new WaitForSeconds(0.1f);

        float startFill = delayBar.fillAmount;

        for (float t = 0;t < 0.25;t += Time.deltaTime)
        {
            delayBar.fillAmount = Mathf.Lerp(startFill, targetFill, t / 0.25f);

            yield return null;
        }

        delayBar.fillAmount = targetFill;
    }

}
