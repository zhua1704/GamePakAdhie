using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    public Slider slider;
    public Color low;
    public Color high;
    public Vector3 offset;
    public BossController bossController; // Reference to BossController

    void Start()
    {
        if (bossController == null)
        {
            bossController = FindObjectOfType<BossController>();
        }
    }

    public void SetHealth(float health, float maxHealth)
    {
        slider.gameObject.SetActive(health < maxHealth);
        slider.value = health;
        slider.maxValue = maxHealth;

        slider.fillRect.GetComponentInChildren<Image>().color = Color.Lerp(low, high, slider.normalizedValue);
    }

    void Update()
    {
        if (bossController != null && slider != null)
        {
            SetHealth(bossController.currentHealth, bossController.maxHealth);
        }
        if (slider != null && Camera.main != null && bossController != null)
        {
            slider.transform.position = Camera.main.WorldToScreenPoint(bossController.transform.position + offset);
        }
    }
}
