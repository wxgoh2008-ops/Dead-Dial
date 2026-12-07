using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    public int Maxhealth = 5;
    private int CurrentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentHealth = Maxhealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage) // this will check for any number it get
    {
        CurrentHealth -= damage;
        Debug.Log(name + "HP: " + CurrentHealth); 

        if (CurrentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
