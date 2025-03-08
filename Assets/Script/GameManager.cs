using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }
    public UIManager uiManager;
    public GameObject uiShowText;
    public Player player;

    public int coinCount = 0;

    private float PlayerCurrentHealth;
    private float PlayerMaxHealth;
    private float PlayerNormaSpeed;
    private float PlayerMeleeAttackDamage;
    private float PlayerAttackAnimSpeed;
    private int PlayerArrowDamage;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else if (instance != null)
            Destroy(gameObject);
        player = FindAnyObjectByType<Player>();
        DontDestroyOnLoad(gameObject);//加载场景时，不销毁对象
    }

    //增加金币
    public void AddCions(int value)
    {
        coinCount += value;

        uiManager.UpdateCionTextUI(coinCount);
    }
    //减少金币
    public void RemoveCions(int value)
    {
        coinCount -= value;

        uiManager.UpdateCionTextUI(coinCount);
    }
    public void ShowText(string str, Vector2 pos, Color color)
    {
        Vector2 screenPosition = Camera.main.WorldToScreenPoint(pos);//世界坐标转换为屏幕坐标
        GameObject text = Instantiate(uiShowText, screenPosition, Quaternion.identity);
        text.transform.SetParent(GameObject.Find("HUD").transform);//UI元素必须有canvas才能显示
        text.GetComponent<UIShowText>().SetText(str, color);
    }
    public void ReturnLogin()
    {
        SceneManager.LoadScene("Login");
    }
    public void ChangeWeaponType()
    {
        if (player.weaponType == WeaponType.Arrow)
        {
            player.weaponType = WeaponType.Sword;
            ShowText("武器类型切换为剑", player.transform.position, Color.yellow);
        }
        else if (player.weaponType == WeaponType.Sword)
        {
            player.weaponType = WeaponType.Arrow;
            ShowText("武器类型切换为弓箭", player.transform.position, Color.yellow);
        }
    }

    public void SaveData()
    {
        player = FindAnyObjectByType<Player>();
        if (player == null)
            return;

        PlayerCurrentHealth = player.CurrrentHealth;
        PlayerMaxHealth = player.MaxHealth;
        PlayerNormaSpeed = player.normalSpeed;
        PlayerMeleeAttackDamage = player.meleeAttackDamage;
        PlayerAttackAnimSpeed = player.attackAnimSpeed;
        PlayerArrowDamage = player.arrowDamage;
    }
    public void LoadDate()
    {
        player = FindAnyObjectByType<Player>();
        if (player == null)
            return;
        player.CurrrentHealth = PlayerCurrentHealth;
        player.MaxHealth = PlayerMaxHealth;
        player.normalSpeed = PlayerNormaSpeed;
        player.meleeAttackDamage = PlayerMeleeAttackDamage;
        player.attackAnimSpeed = PlayerAttackAnimSpeed;
        player.arrowDamage = PlayerArrowDamage;
    }

}
