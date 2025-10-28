using UnityEngine;


public class FrySoundController : MonoBehaviour
{
    [SerializeField] AudioSource _source;

    AudioClip _clip;

    [SerializeField] Collider2DContacts _panSurface;
    [SerializeField] float _thresholdToPlay;
    [SerializeField] AudioFadeController _pauseController;
    float _thresholdTimer;
    private void Awake()
    {
        _clip = _source.clip;

        _thresholdTimer = _thresholdToPlay;

        _pauseController.audioSource = _source;
    }
    void Update()
    {
        if (_panSurface.CurrentContactPoints.Count == 0)
        {
            _pauseController.PauseWithFade();
            _thresholdTimer = _thresholdToPlay;
        }
        else
        {
            _pauseController.StopFade();
            _thresholdTimer -= Time.deltaTime;
            if (_thresholdTimer < 0)
            {
                if (_source.isPlaying == false)
                {
                    _source.clip = _clip;
                    _source.Play();
                }
            }
        }
    }
}
