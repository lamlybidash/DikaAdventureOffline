using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public SoundDatabase database;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Volume")]
    [Range(0, 1)] public float bgmVolume = 1f;
    [Range(0, 1)] public float sfxVolume = 1f;

    void Awake()
    {
        Instance = this;
        database.Init();
    }

    void Update()
    {
        bgmSource.volume = bgmVolume;
        sfxSource.volume = sfxVolume;
    }

    // 🎵 Play BGM
    public void PlayBGM(string id, bool loop = true)
    {
        var sound = database.Get(id);
        if (sound == null) return;

        bgmSource.clip = sound.clip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }

    // 🔊 Play SFX
    public void PlaySFX(string id)
    {
        var sound = database.Get(id);
        if (sound == null) return;

        sfxSource.PlayOneShot(sound.clip, sound.volume);
    }
}