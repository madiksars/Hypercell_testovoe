using System.Collections;
using UnityEngine;

public class ChangeMaterial : MonoBehaviour
{
    public SkinnedMeshRenderer bodyRenderer;
    public Material deadMaterial;
    public int materialIndex = 0;
    public float fadeDuration = 1f;

    public void Die()
    {
        StartCoroutine(FadeFromWhite());
    }

    IEnumerator FadeFromWhite()
    {
        Material[] mats = bodyRenderer.materials;
        mats[materialIndex] = new Material(deadMaterial);
        bodyRenderer.materials = mats;

        Material m = bodyRenderer.materials[materialIndex];
        
        // Включаем emission
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", Color.white * 3f);
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float lerp = 1f - (t / fadeDuration);
            m.SetColor("_EmissionColor", Color.white * lerp * 3f);
            yield return null;
        }

        m.SetColor("_EmissionColor", Color.black);
        m.DisableKeyword("_EMISSION");
    }
}