using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class GameSceneManager : MonoBehaviour
{
    public void ReloadLevel()
    {
        StartCoroutine(ReloadLevelCoroutine()); 
    }
    IEnumerator ReloadLevelCoroutine()
    {
        yield return new WaitForSeconds(2f); // Wait for 2 seconds before reloading            
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }


}
