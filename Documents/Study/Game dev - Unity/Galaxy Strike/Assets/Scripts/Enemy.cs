using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject DestroyedShipVFX;
    [SerializeField] float health = 100f;
    [SerializeField] int scoreValue = 10;

    Scoreboard scoreboard;

    void Start()
    {
        scoreboard = FindFirstObjectByType<Scoreboard>();
    }

    void OnParticleCollision(GameObject other)
    {
        ProcessHit();
    }
    void ProcessHit()
    {
        health -= 20f;
        if (health <= 0f)
        {
            scoreboard.IncreaseScore(scoreValue);
            Instantiate(DestroyedShipVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }
}
