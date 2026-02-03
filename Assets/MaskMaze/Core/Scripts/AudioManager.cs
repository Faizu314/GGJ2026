using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    Click,
    Swipe,
    Shift,
    Win,
}

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource m_Source;

    [SerializeField] private List<AudioData> m_Sounds;

    [System.Serializable]
    private struct AudioData
    {
        [Range(0f, 1f)] public float Volume;
        public SoundType Type;
        public AudioClip Clip;
    }
    
    public void PlaySound(SoundType soundType)
    {
        var data = GetAudioData(soundType);
        m_Source.volume = data.Volume;
        m_Source.clip = data.Clip;
        m_Source.PlayOneShot(m_Source.clip);
    }

    private AudioData GetAudioData(SoundType soundType)
    {
        foreach (var sound in m_Sounds)
            if (sound.Type == soundType)
                return sound;
        
        return default;
    }
}
