using UnityEngine;
using DG.Tweening;

public class CameraShake : Singleton<CameraShake>
{
    public void Shake(float duration = 0.15f, float magnitude = 0.2f, int vibrato = 20)
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        cam.transform.DOComplete();
        cam.transform.DOShakePosition(duration, magnitude, vibrato);
    }
}
