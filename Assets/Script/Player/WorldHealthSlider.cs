using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WorldHealthSlider : MonoBehaviour
{ 
    public Slider worldHealthSlider;
    public void UpdateWorldHealthSlider(float _maxHealth, float _currentHealth)
    {
        worldHealthSlider.maxValue = _maxHealth;
        worldHealthSlider.value = _currentHealth;
    }
}
