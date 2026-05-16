using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;

    public AudioClip backgroundMusicMenu;
    public AudioClip backgroundMusicGame;
    public AudioClip backgroundMusicDeath;
    public AudioClip backgroundMusicIntermission;
    public AudioClip rumbling;

    public AudioClip playerHit;
    public AudioClip enemyHit;
    public AudioClip heal;
    public AudioClip slash;
    public AudioClip coin;
    public AudioClip dash;
    public AudioClip potSmash;
    public AudioClip death;
    public AudioClip powerup;
    public AudioClip buy;

    public float fadeDuration = 2.0f;

    void Start()
    {
        sfxSource.volume = 0.5f;
        musicSource.volume = 0.5f;
        musicSource.loop = true;
    }
    
    public void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void playMenuMusic() {
        musicSource.Stop();
        musicSource.clip = backgroundMusicMenu;
        musicSource.Play();
    }

    public void playGameMusic() {
        musicSource.Stop();
        musicSource.clip = backgroundMusicGame;
        musicSource.Play();
    }

    public void playDeathMusic() {
        musicSource.Stop();
        musicSource.clip = backgroundMusicDeath;
        musicSource.Play();
    }

    public void playIntermission() {
        musicSource.Stop();
        musicSource.clip = backgroundMusicIntermission;
        musicSource.Play();
    }

    public void startRumbling() {
        StartCoroutine(BossTheme(rumbling));
    }

    private IEnumerator BossTheme(AudioClip bossTheme)
    {
        yield return new WaitForSeconds(0.5f);
        float startVolume = musicSource.volume;
        float elapsedTime = 0.0f;

        while (elapsedTime < fadeDuration)
        {
            musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        musicSource.volume = 0f;

        musicSource.Stop();
        musicSource.clip = bossTheme;
        musicSource.Play();

        elapsedTime = 0.0f;

        while (elapsedTime < fadeDuration)
        {
            musicSource.volume = Mathf.Lerp(0f, startVolume, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
    }
}
