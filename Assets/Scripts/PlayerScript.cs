using UnityEngine;
using System.Collections;
using static UnityEngine.Rendering.DebugUI;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] private float maxHP = 100;
    private Material material;
    private float currentHP;
    private Coroutine waveLerpCoroutine;

    private void Start()
    {
        material = GetComponent<Renderer>().material;
        material.SetFloat("_WaveHeight1", 14);
        currentHP = maxHP;
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        OnTakingDamage();
        if (currentHP <= 0)
        {
            Destroy(gameObject);
        }
    }

    void OnTakingDamage()
    {
        float waveHeight = (1 - currentHP / maxHP) * 10;
        float targetValue = 14 - waveHeight;

        if (waveLerpCoroutine != null)
            StopCoroutine(waveLerpCoroutine);

        waveLerpCoroutine = StartCoroutine(LerpWaveHeight(targetValue, 0.3f));
    }

    IEnumerator LerpWaveHeight(float targetValue, float duration)
    {
        float startValue = material.GetFloat("_WaveHeight1");
        float time = 0f;

        while (time < duration)
        {
            float value = Mathf.Lerp(startValue, targetValue, time / duration);
            material.SetFloat("_WaveHeight1", value);
            time += Time.deltaTime;
            yield return null;
        }

        material.SetFloat("_WaveHeight1", targetValue);
    }
}
