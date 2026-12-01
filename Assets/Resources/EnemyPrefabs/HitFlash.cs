using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private float flashDuration = 0.1f;

    private SpriteRenderer[] renderers;
    private Material[] originalMaterials;
    private Material whiteFlashMaterial;
    private Coroutine flashRoutine;

    private void Awake()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        originalMaterials = new Material[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            originalMaterials[i] = renderers[i].sharedMaterial;

        Shader textShader = Shader.Find("Custom/SolidHitFlash");
        if (textShader != null)
            whiteFlashMaterial = new Material(textShader);
    }

    public void Flash()
    {
        if (whiteFlashMaterial == null || renderers.Length == 0) return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].material = whiteFlashMaterial;
                renderers[i].color = Color.white;
            }
        }

        yield return new WaitForSeconds(flashDuration);

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
                renderers[i].sharedMaterial = originalMaterials[i];
        }

        flashRoutine = null;
    }

    private void OnDestroy()
    {
        if (whiteFlashMaterial != null)
            Destroy(whiteFlashMaterial);
    }
}