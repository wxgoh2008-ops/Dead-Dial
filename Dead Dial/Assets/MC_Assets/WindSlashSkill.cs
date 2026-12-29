using UnityEngine;
using System.Collections.Generic;

public class WindSlashSkill : MonoBehaviour
{
    public int damage = 1;
    public bool pierce = true;

    private HashSet<GameObject> alreadyHit = new HashSet<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!alreadyHit.Add(other.gameObject)) return;

        if (other.TryGetComponent(out EnemyHealth e))
        {
            e.TakeDamage(damage);
        }
        else if (other.TryGetComponent(out BossHealth b))
        {
            b.TakeDamage(damage);
        }
        else
        {
            return;
        }

        if (!pierce) Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
