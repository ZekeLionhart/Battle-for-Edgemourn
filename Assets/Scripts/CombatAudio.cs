using UnityEngine;

public class CombatAudio : MonoBehaviour
{
    private class Voice
    {
        public AudioSource source;
        public CombatSound sound;
        public float volume;
        public int request;
        public Component owner;
    }

    public static CombatAudio Instance { get; private set; }

    [SerializeField, Min(2)] private int capacity = 32;
    private Voice[] voices;
    private int requestId;
    private bool resultsVisible;
    private bool paused;
    private float volume;

    private void Awake()
    {
        Instance = this;
        voices = new Voice[capacity];
        for (int i = 0; i < capacity; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            voices[i] = new Voice { source = source };
        }
    }

    private void OnEnable()
    {
        SettingsManager.UpdateSettings += SetVolume;
        PauseManager.SetPauseVolume += SetPauseVolume;
        ResultViewer.CallSFXStop += StopCombat;
    }

    private void Start()
    {
        SetVolume(SettingsManager.Instance.CurrentSettings);
    }

    private void OnDisable()
    {
        SettingsManager.UpdateSettings -= SetVolume;
        PauseManager.SetPauseVolume -= SetPauseVolume;
        ResultViewer.CallSFXStop -= StopCombat;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void SetVolume(SettingsData data)
    {
        volume = AudioManager.GetVolume(data, AudioTypes.SFX);
        foreach (Voice voice in voices)
            voice.source.volume = paused || resultsVisible ? 0f : volume * voice.volume;
    }

    private void SetPauseVolume(float multiplier)
    {
        paused = multiplier != 1f;
        SetVolume(SettingsManager.Instance.CurrentSettings);
    }

    private void StopCombat()
    {
        resultsVisible = true;
        foreach (Voice voice in voices)
            voice.source.Stop();
    }

    public void StopSound(CombatSound sound, Component owner)
    {
        foreach (Voice voice in voices)
            if (voice.owner == owner && voice.sound == sound)
                voice.source.Stop();
    }

    public void Play(CombatSound sound, Component owner = null)
    {
        if (paused || resultsVisible) return;

        if (owner != null) StopSound(sound, owner);

        int free = 0;
        int playing = 0;
        for (int i = 0; i < voices.Length; i++)
        {
            Voice voice = voices[i];
            if (!voice.source.isPlaying)
            {
                voice.sound = null;
                voice.owner = null;
                free++;
            }
            else if (voice.sound == sound && IsFirstLayer(i))
                playing++;
        }

        // Reserve the whole effect so a footstep never loses its armour layer.
        if (playing >= sound.MaxOverlap || free < sound.Layers.Length) return;

        requestId++;
        int index = 0;
        foreach (CombatSound.Layer layer in sound.Layers)
        {
            while (voices[index].sound != null) index++;
            Voice voice = voices[index++];
            voice.request = requestId;
            voice.owner = owner;
            voice.sound = sound;
            voice.volume = layer.volume;
            voice.source.volume = volume * layer.volume;
            voice.source.pitch = sound.RandomPitch;
            voice.source.clip = layer.clip;
            voice.source.Play();
        }
    }

    private bool IsFirstLayer(int index)
    {
        for (int i = 0; i < index; i++)
            if (voices[i].sound != null && voices[i].request == voices[index].request)
                return false;

        return true;
    }
}
