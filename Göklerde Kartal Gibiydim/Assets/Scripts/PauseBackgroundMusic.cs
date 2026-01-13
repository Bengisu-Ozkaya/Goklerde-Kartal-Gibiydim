using UnityEngine;

public class PauseBackgroundMusic : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PauseMusicDeath()
    {
        BackgroundMusic.instance.gameObject.GetComponent<AudioSource>().Pause();
    }
}
