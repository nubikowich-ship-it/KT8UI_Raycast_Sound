using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]

public class VolumeSlider : MonoBehaviour
{
    [Header("Микшер")]
    public AudioMixer audioMixer;
    public string mixerParameterName = "MusicVolume";

    [Header("Точки громкости (дБ)")]
    public float minDb = -80f;  
    public float midDb = 0f;  
    public float maxDb = 20f;  

    private Slider _slider;

    void Start()
    {
        _slider = GetComponent<Slider>();
        _slider.minValue = 0f;
        _slider.maxValue = 1f;
        _slider.wholeNumbers = false;

        SyncFromMixer();

        _slider.onValueChanged.AddListener(OnSliderChanged);
    }

    void OnDestroy()
    {
        if (_slider != null)
            _slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    public void SyncFromMixer()
    {
        if (audioMixer != null && audioMixer.GetFloat(mixerParameterName, out float currentDb))
        {
            _slider.SetValueWithoutNotify(DbToSlider(currentDb));
        }
        else
        {
            Debug.LogWarning($"Параметр '{mixerParameterName}' не найден. " +
                             "Проверьте Expose 'Volume' в микшере.");
            _slider.SetValueWithoutNotify(0.5f); 
        }
    }

    private void OnSliderChanged(float value)
    {
        audioMixer.SetFloat(mixerParameterName, SliderToDb(value));
    }


    public float SliderToDb(float value)
    {
        value = Mathf.Clamp01(value);
        return (value <= 0.5f)
            ? Mathf.Lerp(minDb, midDb, value / 0.5f)
            : Mathf.Lerp(midDb, maxDb, (value - 0.5f) / 0.5f);
    }

    public float DbToSlider(float db)
    {
        return (db <= midDb)
            ? Mathf.Clamp01((db - minDb) / (midDb - minDb)) * 0.5f
            : 0.5f + Mathf.Clamp01((db - midDb) / (maxDb - midDb)) * 0.5f;
    }
}