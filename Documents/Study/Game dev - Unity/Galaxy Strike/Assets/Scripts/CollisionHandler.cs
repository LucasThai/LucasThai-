using UnityEngine;

public class CollisionHandler : MonoBehaviour
{

    [SerializeField] GameObject PlayerExplosionVFX;
    [SerializeField] float collisionDelay = 2f;

    GameSceneManager gameSceneManager;

    bool ActivateCollision = false;

    void Start()
    {

        Invoke("enableCollision", collisionDelay); 
        gameSceneManager = FindFirstObjectByType<GameSceneManager>();
    }


    void enableCollision()
    {
        ActivateCollision = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (ActivateCollision)
        {   
            gameSceneManager.ReloadLevel();
            Instantiate(PlayerExplosionVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);


        }   
        
    }
}
