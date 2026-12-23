using UnityEngine;

public class Player_Health : MonoBehaviour
{
    public Player_Skills Skills;
    public int MaxHealth = 5;
    private int CurrentHealth;
    public bool IsImmune;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentHealth = MaxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TakeDamage(int damage) // this will check for any number it get
    {
        if (IsImmune) return;

        CurrentHealth -= damage;
        Skills.CancelHeal();
        Debug.Log(name + "HP: " + CurrentHealth);

        if (CurrentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
    public void Heal(int amount)
    {
        if (CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);
        Debug.Log("HP: " + CurrentHealth);
    }
}
