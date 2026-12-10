using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MusicManager : MonoBehaviour, IService
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private List<Music> _musicList = new();
    [SerializeField] private bool _playWithDepends = false;
    private MusicTime _time;
    private TimeManager _timeManager;
    private bool _isPlaying = false;

    private Coroutine _musicCoroutine;

    private void Start()
    {
        _timeManager = ServiceLocator.Instance.GetService<TimeManager>();
        _timeManager.OnSunset += () => _time = MusicTime.Night;
        _timeManager.OnSunrise += () => _time = MusicTime.Day;

        if(_musicCoroutine != null)
        {
            _audioSource.Stop();
            StopCoroutine(_musicCoroutine);
        }

        if (_playWithDepends)
        {
            PlayMusicDependsOnDayTime();
            return;
        }

        PlayMusic();
    }

    public void ToggleMusic(bool force = false)
    {
        if (_isPlaying && !force) return;
        if (!_timeManager)
        {
            _timeManager = ServiceLocator.Instance.GetService<TimeManager>();
        }

        _playWithDepends = !_playWithDepends;
        if (_musicCoroutine != null)
        {
            _audioSource.Stop();
            StopCoroutine(_musicCoroutine);
        }
        _isPlaying = true;

        if(_playWithDepends)
        {
            PlayMusicDependsOnDayTime();
            return;
        }

        PlayMusic();
    }


    public void PlayMusic()
    {
        _musicCoroutine = StartCoroutine(PlayMusicEnumerator());
    }

    public void PlayMusicDependsOnDayTime()
    {
        _musicCoroutine = StartCoroutine(PlayMusicDependsOnDayTimeEnumerator());
    }

    private IEnumerator PlayMusicDependsOnDayTimeEnumerator()
    {
        while (true)
        {
            var clips = _musicList.Where(x => x.Time == _time).ToList();
            if (!clips.Any()) continue;
            var clip = clips.Random();
            var length = clip.Mus.length;

            _audioSource.PlayOneShot(clip.Mus);
            yield return new WaitForSeconds(length + 1f);
        }
    }

    private IEnumerator PlayMusicEnumerator()
    {
        while (true)
        {
            var clip = _musicList.Random();
            if (clip == null)
            {
                print("no music");
                break;
            }
            var length = clip.Mus.length;

            _audioSource.PlayOneShot(clip.Mus);
            yield return new WaitForSeconds(length + 1f);
        }
    }
}
