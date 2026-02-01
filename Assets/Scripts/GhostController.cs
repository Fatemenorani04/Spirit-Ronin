using UnityEngine;

public class GhostController : MonoBehaviour
{
    public GhostType ghostType = GhostType.Bad;
    public SwipeDirection requiredSwipe = SwipeDirection.Right;

    [Header("Score")]
    public int badScore = 10;
    public int goodScore = 5;

    [Header("Wrong Action Penalty")]
    public bool punishWrong = true;
    public int wrongLifePenalty = 1;

    [Header("Splitter")]
    public bool isSplitter = false;
    public bool isSplitChild = false;
    public float splitChildScale = 0.75f;
    public SplitRewardGroup rewardGroup;

    bool resolved = false;

    public void CorrectAction()
    {
        if (resolved) return;
        resolved = true;

        if (ghostType == GhostType.Good)
            GameManager.Instance.AddScore(goodScore);

        if (ghostType == GhostType.Bad && isSplitChild && rewardGroup != null)
            rewardGroup.ChildKilled();

        if (ghostType == GhostType.Bad && isSplitter && !isSplitChild)
            SplitIntoTwo();

        Destroy(gameObject);
    }

    public void WrongActionNoDestroy()
    {
        if (resolved) return;

        if (punishWrong)
            GameManager.Instance.LoseLife(wrongLifePenalty);
    }

    public bool IsResolved()
    {
        return resolved;
    }

    void SplitIntoTwo()
    {
        var spawner = FindObjectOfType<Spawner>();
        Transform parent = null;
        Transform center = null;

        if (spawner != null)
        {
            parent = spawner.GetSpawnedParent();
            center = spawner.centerPoint;
        }

        var groupGO = new GameObject("SplitRewardGroup");
        var group = groupGO.AddComponent<SplitRewardGroup>();
        group.remaining = 2;

        for (int i = 0; i < 2; i++)
        {
            Vector3 offset = new Vector3(i == 0 ? -0.4f : 0.4f, 0.2f, 0f);
            GameObject child = Instantiate(gameObject, transform.position + offset, Quaternion.identity, parent);

            var childCtrl = child.GetComponent<GhostController>();
            if (childCtrl != null)
            {
                childCtrl.isSplitter = false;
                childCtrl.isSplitChild = true;
                childCtrl.rewardGroup = group;
                childCtrl.resolved = false;
            }

            child.transform.localScale = transform.localScale * splitChildScale;

            var mover = child.GetComponent<GhostMover>();
            if (mover != null && mover.target == null && center != null)
                mover.target = center;
        }
    }
}
