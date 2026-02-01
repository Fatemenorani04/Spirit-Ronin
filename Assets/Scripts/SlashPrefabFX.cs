using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SlashPrefabFX : MonoBehaviour
{
    [Header("Timing")]
    public float appearTime = 0.04f;
    public float fadeTime = 0.12f;

    [Header("Alpha")]
    public float startAlpha = 0f;
    public float peakAlpha = 1f;
    public AnimationCurve appearAlphaCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public AnimationCurve fadeAlphaCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);

    [Header("Length")]
    [Range(0.01f, 1f)]
    public float startLengthRatio = 0.20f;
    public AnimationCurve appearLengthCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Width Punch")]
    public bool widthPunch = true;
    public float widthPunchMul = 1.15f;

    SpriteRenderer sr;
    Color baseColor;

    float targetLengthX;
    float baseY;
    float baseZ;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;

        baseY = transform.localScale.y;
        baseZ = transform.localScale.z;
    }

    public void Setup(float finalLengthX)
    {
        targetLengthX = Mathf.Max(0.0001f, finalLengthX);
    }

    void OnEnable()
    {
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        if (targetLengthX <= 0.0001f)
            targetLengthX = transform.localScale.x;

        SetAlpha(startAlpha);
        transform.localScale = new Vector3(targetLengthX * startLengthRatio, baseY, baseZ);

        float t = 0f;
        while (t < appearTime)
        {
            float n = appearTime <= 0f ? 1f : t / appearTime;

            float kLen = appearLengthCurve.Evaluate(n);
            float kA = appearAlphaCurve.Evaluate(n);

            float curX = Mathf.Lerp(targetLengthX * startLengthRatio, targetLengthX, kLen);
            float curA = Mathf.Lerp(startAlpha, peakAlpha, kA);

            float y = baseY;
            if (widthPunch)
            {
                float punch = Mathf.Lerp(widthPunchMul, 1f, n);
                y *= punch;
            }

            transform.localScale = new Vector3(curX, y, baseZ);
            SetAlpha(curA);

            t += Time.deltaTime;
            yield return null;
        }

        t = 0f;
        while (t < fadeTime)
        {
            float n = fadeTime <= 0f ? 1f : t / fadeTime;
            float a = peakAlpha * fadeAlphaCurve.Evaluate(n);
            SetAlpha(a);

            t += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }

    void SetAlpha(float a)
    {
        Color c = baseColor;
        c.a = a;
        sr.color = c;
    }
}
