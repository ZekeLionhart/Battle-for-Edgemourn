using UnityEngine;

public class PlayCombatSound : MonoBehaviour
{
    [SerializeField] private CombatSound sound;

    private void OnEnable()
    {
        CombatAudio.Instance.Play(sound, this);
    }

    private void OnDisable()
    {
        if (CombatAudio.Instance != null)
            CombatAudio.Instance.StopSound(sound, this);
    }
}
