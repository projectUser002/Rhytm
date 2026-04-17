using UnityEngine;
using UnityEngine.Events;

public class Shield : MonoBehaviour
{
    [SerializeField] public float duration = 0.5f;
    [SerializeField] private bool reduceDamageInsteadOfBlock = false; // опционально
    [SerializeField] private float damageReductionPercent = 0.5f;

    public UnityEvent OnShieldActivated;
    public UnityEvent OnShieldDeactivated;

    private bool isActive = false;
    private float timer = 0f;

    public bool IsActive => isActive;

    public void Activate()
    {
        isActive = true;
        timer = duration;
        OnShieldActivated?.Invoke();
        StopAllCoroutines();
        StartCoroutine(ShieldTimerRoutine());
    }

    private System.Collections.IEnumerator ShieldTimerRoutine()
    {
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            yield return null;
        }
        Deactivate();
    }

    public void Deactivate()
    {
        if (!isActive) return;
        isActive = false;
        timer = 0;
        OnShieldDeactivated?.Invoke();
    }

    public int ProcessIncomingDamage(int damage)
    {
        if (!isActive) return damage;

        if (reduceDamageInsteadOfBlock)
            return Mathf.RoundToInt(damage * (1f - damageReductionPercent));
        else
            return 0;
    }
}