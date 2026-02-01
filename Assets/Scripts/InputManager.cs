using UnityEngine;

public class InputManager : MonoBehaviour
{
    public float minSwipeDistance = 80f;
    public float maxSwipeTime = 0.6f;

    public SlashFX slashFX;

    Vector2 startPos;
    float startTime;
    GhostController selected;

    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
#if UNITY_EDITOR
        HandleMouse();
#else
        HandleTouch();
#endif
    }

    public void OnStartButton()
    {
        if (AudioManager.I != null) AudioManager.I.PlayUIClick();
    }

    public void OnPlayAgainButton()
    {
        if (AudioManager.I != null) AudioManager.I.PlayUIClick();
    }

    void HandleMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startPos = Input.mousePosition;
            startTime = Time.time;
            selected = RaycastGhost(startPos);
        }

        if (Input.GetMouseButtonUp(0))
        {
            Vector2 endPos = Input.mousePosition;
            FinishInput(endPos);
        }
    }

    void HandleTouch()
    {
        if (Input.touchCount == 0) return;
        Touch t = Input.GetTouch(0);

        if (t.phase == TouchPhase.Began)
        {
            startPos = t.position;
            startTime = Time.time;
            selected = RaycastGhost(startPos);
        }

        if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
        {
            Vector2 endPos = t.position;
            FinishInput(endPos);
        }
    }

    void FinishInput(Vector2 endPos)
    {
        float dt = Time.time - startTime;

        Vector2 delta = endPos - startPos;
        bool isSwipe = (delta.magnitude >= minSwipeDistance) && (dt <= maxSwipeTime);

        if (isSwipe)
        {
            if (slashFX != null) slashFX.Play(startPos, endPos);

            if (selected == null)
            {
                selected = null;
                return;
            }

            DoSwipe(selected, delta);
        }
        else
        {
            if (selected != null) DoTap(selected);
        }

        selected = null;
    }

    void DoTap(GhostController g)
    {
        if (g.ghostType == GhostType.Good)
        {
            if (AudioManager.I != null) AudioManager.I.PlayGoodGhost();
            g.CorrectAction();
        }
    }

    void DoSwipe(GhostController g, Vector2 delta)
    {
        SwipeDirection dir = GetSwipeDir(delta);

        if (g.ghostType == GhostType.Bad)
        {
            if (g.requiredSwipe == dir) g.CorrectAction();
            else g.WrongActionNoDestroy();
        }
    }

    SwipeDirection GetSwipeDir(Vector2 delta)
    {
        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            return (delta.x > 0) ? SwipeDirection.Right : SwipeDirection.Left;
        else
            return (delta.y > 0) ? SwipeDirection.Up : SwipeDirection.Down;
    }

    GhostController RaycastGhost(Vector2 screenPos)
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return null;

        Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -cam.transform.position.z));
        Collider2D col = Physics2D.OverlapPoint(world);
        if (col == null) return null;

        return col.GetComponent<GhostController>();
    }
}
