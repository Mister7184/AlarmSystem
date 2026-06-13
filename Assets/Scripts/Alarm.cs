using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Alarm : MonoBehaviour
{
    [SerializeField] private float _volumeChangeSpeed;
    [SerializeField] private HouseDetector _detector;

    private AudioSource _audioSource;
    private bool _isCrookInside;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.volume = 0f;
        _audioSource.Play();
    }

    private void OnEnable()
    {
        _detector.CrookStateChanged += OnCrookStateChanged;
    }

    private void OnDisable()
    {
        _detector.CrookStateChanged -= OnCrookStateChanged;
    }

    private void Update()
    {
        float targetVolume = _isCrookInside ? 1f : 0f;

        _audioSource.volume = Mathf.MoveTowards(_audioSource.volume, targetVolume, _volumeChangeSpeed * Time.deltaTime);
    }

    private void OnCrookStateChanged(bool isInside) 
    {
        _isCrookInside = isInside;
    }
}
