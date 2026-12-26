using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;

public class AudioManager : MonoBehaviour
{
    private AudioSource audioSource;

    public AudioClip sandStep;  // TODO: put these in a single place
    public AudioClip stoneStep;
    public AudioClip punch;
    public AudioClip blade;
    public AudioClip gun;
    public AudioClip snip;

    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayStep()
    {
        Character currChar = GetComponent<Character>();
        if (currChar != PartyController.Instance.activePartyMember && currChar != CombatManager.Instance.activeCombatant) return;  // only active characters should have footsteps (to keep noise down)

        LayerMask layerMask = LayerMask.GetMask("Ground");

        if(Physics.Raycast(currChar.transform.position, Vector3.down, out RaycastHit hit, 10, layerMask))
        {
            if(hit.collider.name.ToLower().Contains("rock") || hit.collider.name.ToLower().Contains("tile")) audioSource.clip = stoneStep;  // TODO: better way to make this call with tags
            else audioSource.clip = sandStep;
        }
        else audioSource.clip = stoneStep;

        //audioSource.clip = stoneStep;
        audioSource.volume = 0.15f;
        audioSource.Play();
    }

    public void PlayPunch()
    {
        audioSource.clip = punch;
        audioSource.volume = 0.5f;
        audioSource.Play();
    }

    public void PlayBlade()
    {
        audioSource.clip = blade;
        audioSource.volume = 0.5f;
        audioSource.Play();
    }

    public void PlayGun()
    {
        audioSource.clip = gun;
        audioSource.volume = 1.0f;
        audioSource.Play();
    }

    public void PlaySnip()
    {
        audioSource.clip = snip;
        audioSource.volume = 0.2f;
        audioSource.Play();
    }
}
