using UnityEngine;

public class HumanoidSfx : MonoBehaviour
{
    public AudioManager charAudio;

    public void Step()
    {
        charAudio.PlayStep();
    }

    public void Punch()
    {
        charAudio.PlayPunch();
    }

    public void Cut()
    {
        charAudio.PlayBlade();
    }

    public void Shoot()
    {
        charAudio.PlayGun();
    }

    public void Snip()
    {
        charAudio.PlaySnip();
    }
}
