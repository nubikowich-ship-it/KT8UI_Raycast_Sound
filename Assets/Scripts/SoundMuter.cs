using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundMuter : MonoBehaviour
{
    public AudioMixer audioMixer;
    public Toggle muteToggle;

    private float _savedMusicVolume;
    private float _savedEffectsVolume;
    private bool _isMuted = false;

    void Start()
    {
        if (muteToggle != null)
            muteToggle.onValueChanged.AddListener(OnMuteChanged);
    }

    void OnMuteChanged(bool isMuted)
    {
        if (isMuted)
        {
            audioMixer.GetFloat("MusicVolume", out _savedMusicVolume);
            audioMixer.GetFloat("EffectsVolume", out _savedEffectsVolume);

            audioMixer.SetFloat("MusicVolume", -80f);
            audioMixer.SetFloat("EffectsVolume", -80f);
            _isMuted = true;
        }
        else
        {
            audioMixer.SetFloat("MusicVolume", _savedMusicVolume);
            audioMixer.SetFloat("EffectsVolume", _savedEffectsVolume);
            _isMuted = false;
        }
    }
}
