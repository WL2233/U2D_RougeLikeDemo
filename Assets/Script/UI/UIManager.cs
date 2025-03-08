using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    [Header("玩家")]
    public Slider healthSlider;
    public Slider dodgeCooldownSlider;
    public Text playerCurrentHealthText;
    public Text playerMaxHeathText;
    [Header("主要")]
    public GameObject gameOverPanel;
    public GameObject buff;
    public Button btnRestart;
    [Header("次要")]
    public Text weaponText;
    public  Text cointext;
    Player player;
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        btnRestart.onClick.AddListener(OnRestartButtonClick);
        cointext.text = GameManager.instance.coinCount.ToString();
        dodgeCooldownSlider.value = 1;
        player = GameManager.instance.player;
    }
    //打开游戏结束面板
    public void ShowGameOverPanel()
    { 
        gameOverPanel.SetActive(true);
    }
    //更新血条UI
    public void UpdateHealthSlider(float _maxHealth, float _currentHealth)
    {
        healthSlider.maxValue = _maxHealth;
        healthSlider.value = _currentHealth;
        playerCurrentHealthText.text = _currentHealth.ToString() + "/";
        playerMaxHeathText.text = _maxHealth.ToString();
    }
    //更新翻滚冷却UI
    public void DodgeCooldownSlider(float _cooldownTime)
    {
        StartCoroutine(UpdataCooldownCoroutine(_cooldownTime));
    }
    public void UpdateCionTextUI(int amount)
    {
        cointext.text = amount.ToString();
    }
    public IEnumerator UpdataCooldownCoroutine(float _cooldownTime)
    {
        dodgeCooldownSlider.maxValue = _cooldownTime;
        dodgeCooldownSlider.value = _cooldownTime;

        float elapsedTime = 0;
        while (elapsedTime < _cooldownTime)
        {
            dodgeCooldownSlider.value = elapsedTime;
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }
    //重新加载场景
    public void OnRestartButtonClick()
    {
        SceneLoader.instance.LoadMainScene();
    }
    public void UpdateWeaponTypeText()
    {
        if (player.weaponType == WeaponType.Arrow)
            weaponText.text = "弓箭";
        if (player.weaponType == WeaponType.Sword)
            weaponText.text = "剑";
    }

}
