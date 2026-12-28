using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 50;
    [SerializeField]private int currentHealth;
    public Slider bossBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        bossBar.maxValue = maxHealth;
        bossBar.value = currentHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        bossBar.value = currentHealth;

        if (currentHealth <= 0)
        {
            bossBar.gameObject.SetActive(false);   // hide the bar
            Destroy(gameObject);
        }
    }
}
