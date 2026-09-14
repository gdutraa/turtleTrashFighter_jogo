using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    public GameObject wallTilemapObject;
    public GameObject bossPrefab;
    public Damageable player;

    private Damageable bossDamageable;
    private bool hasTriggered;

    private void Awake()
    {
        if (bossPrefab != null)
        {
            bossDamageable = bossPrefab.GetComponent<Damageable>();
        }
    }

    private void Update()
    {
        reativate();
        deactivateWallIfBossDead();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || hasTriggered)
        {
            return;
        }

        if (player == null)
        {
            player = other.GetComponent<Damageable>();
        }

        if (wallTilemapObject != null)
        {
            wallTilemapObject.SetActive(true);
        }

        if (bossPrefab != null)
        {
            bossPrefab.SetActive(true);
        }

        hasTriggered = true;
    }

    public void reativate()
    {
        if (hasTriggered && bossDamageable != null && bossDamageable.currentHealth > 0 &&
            player != null && player.currentHealth <= 0)
        {
            hasTriggered = false;

            if (wallTilemapObject != null)
            {
                wallTilemapObject.SetActive(false);
            }
        }
    }

    public void deactivateWallIfBossDead()
    {
        if (hasTriggered && bossDamageable != null && bossDamageable.currentHealth <= 0)
        {
            if (wallTilemapObject != null)
            {
                wallTilemapObject.SetActive(false);
            }
        }
    }
}
