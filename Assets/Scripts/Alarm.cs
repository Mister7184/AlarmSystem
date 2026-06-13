using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Alarm : MonoBehaviour
{
    [SerializeField] private float _volumeChangeSpeed;
    [SerializeField] private HouseDetector _detector;

    private AudioSource _audioSource;
    private float _maxVolume = 1f;
    private float _minVolume = 0f;
    private Coroutine _volumeRoutine;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.volume = 0f;
        _audioSource.Play();
    }

    private void OnEnable()
    {
        _detector.CrookEntered += OnCrookEntered; 
        _detector.CrookExited += OnCrookExited;
    }

    private void OnDisable()
    {
        _detector.CrookEntered -= OnCrookEntered;
        _detector.CrookExited -= OnCrookExited;
    }

    private void StartVolumeChange(float volume) 
    {
        if (_volumeRoutine != null)
            StopCoroutine(_volumeRoutine);

        _volumeRoutine = StartCoroutine(ChangeVolume(volume)); 
    }

    private IEnumerator ChangeVolume(float targetVolume)
    {
        while (_audioSource.volume != targetVolume)
        {
            _audioSource.volume = Mathf.MoveTowards(_audioSource.volume, targetVolume, _volumeChangeSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private void OnCrookEntered() => StartVolumeChange(_maxVolume);

    private void OnCrookExited() => StartVolumeChange(_minVolume);
}
