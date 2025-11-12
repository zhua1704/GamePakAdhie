using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public Text enemyProgressText;
    public Image PlayerHealthBar;
    public float PlayerHealthBarFullX = 100;

    public GameObject gameOverUI;
    public GameObject LevelCompleteUI;

    public PlayerController player;

    void Update()
    {
        if (enemyProgressText)
        {
            enemyProgressText.text = ScoreManager.currentEnemyProgress + " of " + ScoreManager.targetEnemyProgress;
        }

        if (PlayerHealthBar)
        {
            Vector2 size = PlayerHealthBar.rectTransform.sizeDelta;
            size.x = player.health / player.healthMax * PlayerHealthBarFullX;

            PlayerHealthBar.rectTransform.sizeDelta = size;
        }

        if (LevelCompleteUI && GameManager.isLevelComplete)
        {
            LevelCompleteUI.SetActive(GameManager.isLevelComplete);
        } else if (gameOverUI && GameManager.isGameOver)
        {
            gameOverUI.SetActive(GameManager.isGameOver);
        }
    }
}