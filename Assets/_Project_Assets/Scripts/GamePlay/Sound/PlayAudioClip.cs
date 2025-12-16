using Scripts.Services.Interfaces;
using UnityEngine;
using Zenject;

public class PlayAudioClip : StateMachineBehaviour
{
    public float t = 0.5f;
    public float modulus = 0f;
    public AudioClip clip;

    float _lastT = -1f;

    private ISettingsProvider _settingsProvider;

    [Inject]
    private void Init(ISettingsProvider settingsProvider)
    {
        _settingsProvider = settingsProvider;
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        float nt = stateInfo.normalizedTime;
        if (modulus > 0f)
            nt %= modulus;

        if (nt >= t && _lastT < t)
        {
            if (_settingsProvider.IsSoundOn)
                AudioSource.PlayClipAtPoint(clip, animator.transform.position);
        }


        _lastT = nt;
    }
}