using UnityEngine;

public class SlashFX : MonoBehaviour
{
    public GameObject slashPrefab;

    public Camera cam;
    public float screenToWorldZ = 10f;

    public float minSwipePixels = 60f;

    public float pixelToWorld = 0.008f;
    public float minLength = 0.6f;
    public float maxLength = 3.0f;

    public float angleOffsetDeg = 0f;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    public void Play(Vector2 startScreen, Vector2 endScreen)
    {
        if (slashPrefab == null) return;
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        Vector2 swipe = endScreen - startScreen;
        float swipePixels = swipe.magnitude;
        if (swipePixels < minSwipePixels) return;

        float angle = Mathf.Atan2(swipe.y, swipe.x) * Mathf.Rad2Deg + angleOffsetDeg;

        float length = swipePixels * pixelToWorld;
        length = Mathf.Clamp(length, minLength, maxLength);

        Vector3 a = cam.ScreenToWorldPoint(new Vector3(startScreen.x, startScreen.y, screenToWorldZ));
        Vector3 b = cam.ScreenToWorldPoint(new Vector3(endScreen.x, endScreen.y, screenToWorldZ));
        Vector3 mid = (a + b) * 0.5f;

        GameObject fx = Instantiate(slashPrefab, mid, Quaternion.Euler(0, 0, angle));

        if (AudioManager.I != null) AudioManager.I.PlaySlash();

        Vector3 s = fx.transform.localScale;
        fx.transform.localScale = new Vector3(length, s.y, s.z);

        SlashPrefabFX prefabFX = fx.GetComponent<SlashPrefabFX>();
        if (prefabFX != null) prefabFX.Setup(length);
    }
}
