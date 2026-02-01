using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }

    public AudioClip slashClip;
    public AudioClip uiClickClip;
    public AudioClip goodGhostClip;
    public AudioClip loseLifeClip;
    public AudioClip reliveClip;

    [Range(0f, 1f)] public float master = 1f;
    [Range(0f, 1f)] public float sfx = 1f;

    AudioSource src;

    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        DontDestroyOnLoad(gameObject);

        src = GetComponent<AudioSource>();
        if (src == null) src = gameObject.AddComponent<AudioSource>();

        src.playOnAwake = false;
        src.loop = false;
        src.spatialBlend = 0f;
    }

    public void PlayOne(AudioClip clip, float volume = 1f, float pitchMin = 0.98f, float pitchMax = 1.02f)
    {
        if (clip == null) return;
        src.pitch = Random.Range(pitchMin, pitchMax);
        src.PlayOneShot(clip, volume * master * sfx);
    }

    public void PlaySlash() => PlayOne(slashClip, 1f, 0.96f, 1.06f);
    public void PlayUIClick() => PlayOne(uiClickClip, 1f, 0.99f, 1.01f);
    public void PlayGoodGhost() => PlayOne(goodGhostClip, 1f, 0.98f, 1.02f);
    public void PlayLoseLife() => PlayOne(loseLifeClip, 1f, 0.98f, 1.02f);
    public void PlayRelive() => PlayOne(reliveClip, 1f, 0.98f, 1.02f);
}
