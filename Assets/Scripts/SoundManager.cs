using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public enum SoundType
{
    MUSIC,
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
}



[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundList;
    [SerializeField] private SoundType sceneMusic;

    private static SoundManager instance;
    private AudioSource sfxSource;
    private AudioSource musicSource;
    private static readonly SoundType[] _goodSounds = {
    SoundType.GOODCHOICE1,
    SoundType.GOODCHOICE2,
    SoundType.GOODCHOICE3,
    SoundType.GOODCHOICE4,
    SoundType.GOODCHOICE5,
    SoundType.GOODCHOICE6
};
    private static readonly SoundType[] _randomSounds = {
    SoundType.RANDOM,
    SoundType.RANDOM2,
    SoundType.RANDOM3,
    SoundType.RANDOM4,
    SoundType.RANDOM5
};
    private static readonly SoundType[] _badSounds =
    {
    SoundType.BADCHOICE1,
    SoundType.BADCHOICE2,
    SoundType.BADCHOICE3,
    SoundType.BADCHOICE4,
    SoundType.BADCHOICE5
};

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
        StartCoroutine(PlayRandomSoundRoutine());
    }
    private IEnumerator PlayRandomSoundRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);

            int randomIndex = Random.Range(0, _randomSounds.Length);
            SoundType chosenSound = _randomSounds[randomIndex];

            PlaySound(chosenSound);
        }
    }
    public static void PlaySound(SoundType sound, float volume = 1f)
    {
        instance.sfxSource.PlayOneShot(instance.soundList[(int)sound], volume);
    }
    public static void PlayRandomGood(float volume = 1f)
    {
        SoundType randomSound = _goodSounds[Random.Range(0, _goodSounds.Length)];
        PlaySound(randomSound, volume);
    }
    public static void PlayRandomBad(float volume = 1f)
    {
        SoundType randomSound = _badSounds[Random.Range(0, _badSounds.Length)];
        PlaySound(randomSound, volume);
    }
}
