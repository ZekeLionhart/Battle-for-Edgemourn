using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Audio/Combat Sound")]
public class CombatSound : ScriptableObject
{
    [Serializable]
    public class Layer
    {
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    [SerializeField] private Layer[] layers;
    [SerializeField, Min(1)] private int maxOverlap = 4;
    [SerializeField] private Vector2 pitchRange = new(0.9f, 1.1f);

    public Layer[] Layers => layers;
    public int MaxOverlap => maxOverlap;
    public float RandomPitch => UnityEngine.Random.Range(pitchRange.x, pitchRange.y);

    public void Play()
    {
        CombatAudio.Instance.Play(this);
    }
}
