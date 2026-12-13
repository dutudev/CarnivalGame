using UnityEngine;
using UnityEngine.SceneManagement;

public enum SoundType
{
    MENUMUSIC,
    BADCHOICE1,
    BADCHOICE2,
    BADCHOICE3,
    BADCHOICE4,
    BADCHOICE5,
    ENDBAD,
    ENDGOOD,
    GOODCHOICE1,
    GOODCHOICE2,
    GOODCHOICE3,
    GOODCHOICE4,
    GOODCHOICE5,
    GOODCHOICE6,
    GOODCHOICE7,
    JESTERHITBAD,
    JESTERHITGOOD1,
    JESTERHITGOOD2,
    RANDOM,
    RANDOM2,
    RANDOM3,
    RANDOM4,
    RANDOM5,
    GAMEMUSIC
}
[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundList;
    [SerializeField] private SoundType sceneMusic;

    private static SoundManager instance;
    private AudioSource sfxSource;
    private AudioSource musicSource;

    private void Awake()
    {
        instance = this;
        sfxSource = GetComponent<AudioSource>();

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
    }

    private void Start()
    {
        musicSource.clip = soundList[(int)sceneMusic];
        musicSource.Play();
    }

    public static void PlaySound(SoundType sound, float volume = 1f)
    {
        instance.sfxSource.PlayOneShot(instance.soundList[(int)sound], volume);
    }
}
