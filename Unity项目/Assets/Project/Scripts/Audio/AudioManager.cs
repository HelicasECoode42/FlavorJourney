using UnityEngine;
using System.Collections.Generic;

namespace FlavorJourney.Audio
{
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("“Ù∆µ‘¥")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;
    
    [Header("“Ù∆µ◊ ‘¥")]
    public AudioClip buttonClickSfx;
    public AudioClip successSfx;
    public AudioClip failSfx;
    public AudioClip coinSfx;
    
    private Dictionary<string, AudioClip> bgmLibrary;
    private Dictionary<string, AudioClip> sfxLibrary;
    
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadAudioLibrary();
    }
    
    private void LoadAudioLibrary()
    {
        bgmLibrary = new Dictionary<string, AudioClip>();
        sfxLibrary = new Dictionary<string, AudioClip>();
        // BGM
        var bgms = Resources.LoadAll<AudioClip>("Audio/BGM");
        foreach (var bgm in bgms)
        {
            bgmLibrary[bgm.name] = bgm;
        }
        // SFX
        var sfxs = Resources.LoadAll<AudioClip>("Audio/SFX");
        foreach (var sfx in sfxs)
        {
            sfxLibrary[sfx.name] = sfx;
        }
    }
    
    public void PlayBGM(string bgmName, bool loop = true)
    {
        if (bgmLibrary.TryGetValue(bgmName, out var clip))
        {
            bgmSource.clip = clip;
            bgmSource.loop = loop;
            bgmSource.Play();
        }
    }
    
    public void PlaySFX(string sfxName)
    {
        if (sfxLibrary.TryGetValue(sfxName, out var clip))
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    
    public void PlayButtonClick()
    {
        if (buttonClickSfx != null)
        {
            sfxSource.PlayOneShot(buttonClickSfx);
        }
    }
}
}