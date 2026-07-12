using System.Collections;
using UnityEngine;

public class EnemyHitReaction : MonoBehaviour
{
    public Color hitColor = Color.red;
    public float flashDuration = 0.1f;

    private Health health;
    private Renderer targetRenderer;
    private Color originalColor;
    private Coroutine flashRoutine;

    void Start()
    {
        health = GetComponent<Health>();
        targetRenderer = GetComponentInChildren<Renderer>();

        if (targetRenderer != null)
            originalColor = targetRenderer.material.color;

        if (health != null)
            health.OnDamaged += PlayHitFlash;
    }

    void OnDestroy()
    {
        if (health != null)
            health.OnDamaged -= PlayHitFlash;
    }

    private void PlayHitFlash()
    {
        if (targetRenderer == null) return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        targetRenderer.material.color = hitColor;

        yield return new WaitForSeconds(flashDuration);

        targetRenderer.material.color = originalColor;
    }
}