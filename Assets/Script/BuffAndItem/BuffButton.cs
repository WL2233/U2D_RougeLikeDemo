using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BuffButton : MonoBehaviour
{
    public Buff buff;
    public Image icon;
    public Text nameText;
    public Text descriptionText;
    public Text costText;
    public Button applyButton;
    public GameObject buffParent;
    private void Start()
    {
        applyButton.onClick.AddListener(buff.Apply);
        applyButton.onClick.AddListener(ApplyButtonEvent);
    }
    private void OnValidate()
    {
        icon.sprite = buff.buffIcon;
        nameText.text = buff.buffName;
        gameObject.name = nameText.text;
        costText.text = "½ð±Ò£º" + buff.cost.ToString();
        descriptionText.text = $"{buff.description}\n+<color=red>{buff.amout}</color>{buff.buffName}";
    }
    private void ApplyButtonEvent()
    { 
        buffParent.SetActive(false);
    }
}
