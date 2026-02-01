using UnityEngine;

public class SplitRewardGroup : MonoBehaviour
{
    public int remaining = 2;

    public void ChildKilled()
    {
        remaining--;
        if (remaining <= 0)
        {
            GameManager.Instance.RefillLives();    
            Destroy(gameObject);
        }
    }
}
