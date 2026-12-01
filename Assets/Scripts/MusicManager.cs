using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Mixer Routing")]
    public AudioMixer mainMixer;
    public AudioMixerGroup musicGroup;
    public AudioMixerGroup sfxGroup;

    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 0.5f;
    public float crossfadeDuration = 1f;
    public AudioClip startingTrack;

    private AudioSource activeSource;
    private AudioSource secondarySource;
    private AudioSource buttonVFX;
    private Coroutine fadeRoutine;
    private Coroutine loopTransitionRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            if (startingTrack != null) Instance.startingTrack = startingTrack;
            if (mainMixer != null) Instance.mainMixer = mainMixer;
            if (musicGroup != null) Instance.musicGroup = musicGroup;
            if (sfxGroup != null) Instance.sfxGroup = sfxGroup;
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;

        EnsureAudioSources();

        SaveData data = SaveSystem.Load();
        if (data != null)
        {
            musicVolume = data.musicVolume;
            sfxVolume = data.sfxVolume;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this) return;

        AudioListener.pause = false;
        AudioListener.volume = 1f;
        EnsureAudioSources();
        ApplyMixerVolumes();

        if (scene.name == "MainMenu" && startingTrack != null)
        {
            StopAllMusicRoutines();
            activeSource.Stop();
            activeSource.clip = startingTrack;
            activeSource.loop = true;
            activeSource.time = 0f;
            activeSource.volume = 1f;
            activeSource.Play();
        }
    }

    void Start()
    {
        if (Instance != this) return;

        AudioListener.pause = false;
        AudioListener.volume = 1f;
        EnsureAudioSources();
        ApplyMixerVolumes();

        if (startingTrack != null && !activeSource.isPlaying)
            PlayMusic(startingTrack, false);
    }

    private void OnValidate()
    {
        if (Application.isPlaying && mainMixer != null)
            ApplyMixerVolumes();
    }

    private void EnsureAudioSources()
    {
        if (activeSource == null)
        {
            activeSource = gameObject.AddComponent<AudioSource>();
            activeSource.loop = true;
            activeSource.playOnAwake = false;
            activeSource.ignoreListenerPause = true;
        }
        activeSource.outputAudioMixerGroup = musicGroup;

        if (secondarySource == null)
        {
            secondarySource = gameObject.AddComponent<AudioSource>();
            secondarySource.loop = true;
            secondarySource.playOnAwake = false;
            secondarySource.ignoreListenerPause = true;
        }
        secondarySource.outputAudioMixerGroup = musicGroup;

        if (buttonVFX == null)
        {
            buttonVFX = gameObject.AddComponent<AudioSource>();
            buttonVFX.loop = false;
            buttonVFX.playOnAwake = false;
            buttonVFX.ignoreListenerPause = true;
        }
        buttonVFX.outputAudioMixerGroup = sfxGroup;
    }

    public void SetMusicVolume(float value)
    {
        if (Instance != null && Instance != this)
        {
            Instance.SetMusicVolume(value);
            return;
        }

        musicVolume = Mathf.Clamp01(value);
        SaveData data = SaveSystem.Load() ?? new SaveData();
        data.musicVolume = musicVolume;
        SaveSystem.Save(data);
        ApplyMixerVolumes();
    }

    public void SetSFXVolume(float value)
    {
        if (Instance != null && Instance != this)
        {
            Instance.SetSFXVolume(value);
            return;
        }

        sfxVolume = Mathf.Clamp01(value);
        SaveData data = SaveSystem.Load() ?? new SaveData();
        data.sfxVolume = sfxVolume;
        SaveSystem.Save(data);
        ApplyMixerVolumes();
    }

    private void ApplyMixerVolumes()
    {
        if (mainMixer == null) return;
        mainMixer.SetFloat("MusicVolume", ToDecibels(musicVolume));
        mainMixer.SetFloat("SFXVolume", ToDecibels(sfxVolume));
    }

    private float ToDecibels(float linear)
    {
        return Mathf.Log10(Mathf.Clamp(linear, 0.0001f, 1f)) * 20f;
    }

    public void PlayMusic(AudioClip newClip, bool crossfade = true)
    {
        if (Instance != null && Instance != this)
        {
            Instance.PlayMusic(newClip, crossfade);
            return;
        }

        if (newClip == null) return;
        EnsureAudioSources();

        if (activeSource.clip == newClip && activeSource.isPlaying && fadeRoutine == null && activeSource.volume >= 0.99f)
            return;

        StopAllMusicRoutines();
        activeSource.loop = true;

        if (!crossfade || !activeSource.isPlaying)
        {
            activeSource.clip = newClip;
            activeSource.time = 0f;
            activeSource.volume = 1f;
            activeSource.Play();
        }
        else
        {
            fadeRoutine = StartCoroutine(CrossfadeRoutine(newClip, crossfadeDuration, false, true));
        }
    }

    public void PlayArenaTrack(AudioClip fullClip, AudioClip loopClip, float entryFadeDuration = 1.5f)
    {
        if (Instance != null && Instance != this)
        {
            Instance.PlayArenaTrack(fullClip, loopClip, entryFadeDuration);
            return;
        }

        if (fullClip == null && loopClip == null) return;
        EnsureAudioSources();

        if ((activeSource.clip == fullClip || activeSource.clip == loopClip) && activeSource.isPlaying && fadeRoutine == null)
            return;

        StopAllMusicRoutines();

        if (!activeSource.isPlaying)
        {
            bool hasIntro = fullClip != null && loopClip != null && fullClip != loopClip;
            AudioClip entryClip = fullClip != null ? fullClip : loopClip;
            activeSource.loop = !hasIntro;
            fadeRoutine = StartCoroutine(FadeInRoutine(entryClip, entryFadeDuration));

            if (hasIntro)
                loopTransitionRoutine = StartCoroutine(ScheduleLoopAfterIntro(fullClip, loopClip));
        }
        else
        {
            AudioClip nextLoop = loopClip != null ? loopClip : fullClip;
            fadeRoutine = StartCoroutine(CrossfadeRoutine(nextLoop, crossfadeDuration, true, true));
        }
    }

    public void FadeOutMusic(float duration = -1f)
    {
        if (Instance != null && Instance != this)
        {
            Instance.FadeOutMusic(duration);
            return;
        }

        EnsureAudioSources();
        if (duration < 0f) duration = crossfadeDuration;
        StopAllMusicRoutines();
        fadeRoutine = StartCoroutine(FadeOutRoutine(duration));
    }

    public void ButtonHover()
    {
        if (Instance != null && Instance != this)
        {
            Instance.ButtonHover();
            return;
        }

        EnsureAudioSources();
        AudioClip clip = Resources.Load<AudioClip>("Audio Files/MenuVFX/ButtonHover");
        if (clip != null) buttonVFX.PlayOneShot(clip, 1f);
    }

    public void ButtonPress()
    {
        if (Instance != null && Instance != this)
        {
            Instance.ButtonPress();
            return;
        }

        EnsureAudioSources();
        AudioClip clip = Resources.Load<AudioClip>("Audio Files/MenuVFX/ButtonP1");
        if (clip != null) buttonVFX.PlayOneShot(clip, 1f);
    }

    public void StopMusic()
    {
        if (Instance != null && Instance != this)
        {
            Instance.StopMusic();
            return;
        }

        EnsureAudioSources();
        StopAllMusicRoutines();
        activeSource.Stop();
        secondarySource.Stop();
        activeSource.volume = 0f;
        secondarySource.volume = 0f;
    }

    private void StopAllMusicRoutines()
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }
        if (loopTransitionRoutine != null)
        {
            StopCoroutine(loopTransitionRoutine);
            loopTransitionRoutine = null;
        }
        if (secondarySource != null && secondarySource.isPlaying)
        {
            secondarySource.Stop();
            secondarySource.volume = 0f;
        }
    }

    private IEnumerator ScheduleLoopAfterIntro(AudioClip fullClip, AudioClip loopClip)
    {
        float remaining = Mathf.Max(0f, fullClip.length - activeSource.time);
        double dspStart = AudioSettings.dspTime + remaining;

        secondarySource.clip = loopClip;
        secondarySource.time = 0f;
        secondarySource.loop = true;
        secondarySource.volume = activeSource.volume;
        secondarySource.PlayScheduled(dspStart);

        while (AudioSettings.dspTime < dspStart)
        {
            secondarySource.volume = activeSource.volume;
            yield return null;
        }

        activeSource.Stop();
        activeSource.volume = 0f;
        activeSource.loop = true;
        (activeSource, secondarySource) = (secondarySource, activeSource);
        loopTransitionRoutine = null;
    }

    private IEnumerator FadeInRoutine(AudioClip newClip, float duration)
    {
        activeSource.clip = newClip;
        activeSource.time = 0f;
        activeSource.volume = 0f;
        activeSource.Play();

        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float t = duration > 0f ? Mathf.Clamp01(timer / duration) : 1f;
            activeSource.volume = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        activeSource.volume = 1f;
        fadeRoutine = null;
    }

    private IEnumerator FadeOutRoutine(float duration)
    {
        float startVolume = activeSource.volume;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float t = duration > 0f ? Mathf.Clamp01(timer / duration) : 1f;
            activeSource.volume = Mathf.Lerp(startVolume, 0f, t);
            yield return null;
        }

        activeSource.Stop();
        activeSource.volume = 0f;
        fadeRoutine = null;
    }

    public static void PlayArenaMusic(SpellsList.Element element)
    {
        if (MusicManager.Instance == null) return;
        AudioClip fullTrack = Resources.Load<AudioClip>($"Audio Files/ArenaMusic/{element}Arena");
        AudioClip loopTrack = Resources.Load<AudioClip>($"Audio Files/ArenaMusic/{element}ArenaLoop");
        MusicManager.Instance.PlayArenaTrack(fullTrack, loopTrack, 1.5f);
        DiscordPresenceManager.Instance?.SetArenaPresence(element);
    }

    private IEnumerator CrossfadeRoutine(AudioClip newClip, float duration, bool syncTime, bool loopTarget)
    {
        secondarySource.clip = newClip;
        secondarySource.loop = loopTarget;
        secondarySource.volume = 0f;

        if (syncTime && activeSource.isPlaying && newClip.length > 0f)
            secondarySource.time = activeSource.time % newClip.length;
        else
            secondarySource.time = 0f;

        secondarySource.Play();

        float timer = 0f;
        float startVolume = activeSource.volume;
        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float t = duration > 0f ? Mathf.Clamp01(timer / duration) : 1f;
            activeSource.volume = Mathf.Lerp(startVolume, 0f, t);
            secondarySource.volume = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        activeSource.Stop();
        activeSource.volume = 0f;
        secondarySource.volume = 1f;
        (activeSource, secondarySource) = (secondarySource, activeSource);
        fadeRoutine = null;
    }
}