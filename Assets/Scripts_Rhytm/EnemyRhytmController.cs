using UnityEngine;
using System.Collections.Generic;

public class EnemyRhythmController : MonoBehaviour
{
    [System.Serializable]
    public class BeatAction
    {
        public enum ActionType { None, Shoot, Shield }
        public ActionType type;
        public float shieldDuration = 0.5f; // если тип Shield
    }

    [Header("Pattern")]
    [SerializeField] private List<BeatAction> pattern = new List<BeatAction>(); // паттерн действий по долям (циклично)

    [Header("Combat")]
    [SerializeField] private int shootDamage = 15;
    [SerializeField] private GameObject projectilePrefab; // если нужны снаряды
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 8f;

    [Header("References")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Shield playerShield;
    [SerializeField] private Shield enemyShield;
    [SerializeField] private Animator animator;
    [SerializeField] private RhythmConductor conductor;

    private int currentBeatIndex = 0;

    private void Start()
    {
        if (conductor == null)
            conductor = FindObjectOfType<RhythmConductor>();

        if (conductor != null)
        {
            conductor.OnBeat += OnBeatHandler;
        }
    }

    private void OnDestroy()
    {
        if (conductor != null)
            conductor.OnBeat -= OnBeatHandler;
    }

    private void OnBeatHandler()
    {
        if (pattern == null || pattern.Count == 0) return;

        BeatAction action = pattern[currentBeatIndex];
        ExecuteAction(action);

        currentBeatIndex = (currentBeatIndex + 1) % pattern.Count;
    }

    private void ExecuteAction(BeatAction action)
    {
        switch (action.type)
        {
            case BeatAction.ActionType.Shoot:
                Shoot();
                break;
            case BeatAction.ActionType.Shield:
                ActivateShield(action.shieldDuration);
                break;
            case BeatAction.ActionType.None:
            default:
                break;
        }
    }

    private void Shoot()
    {
        if (animator != null)
            animator.SetTrigger("Attack");

        if (projectilePrefab != null && firePoint != null)
        {
            GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 direction = (playerHealth.transform.position - firePoint.position).normalized;
                rb.velocity = direction * projectileSpeed;
            }
            Projectile projScript = proj.AddComponent<Projectile>();
            projScript.Initialize(shootDamage, playerHealth, playerShield);
        }
        else
        {
            DealDamageToPlayer(shootDamage);
        }

        Debug.Log("Враг стреляет!");
    }

    private void DealDamageToPlayer(int damage)
    {
        if (playerHealth == null || playerHealth.IsDead) return;

        int finalDamage = damage;
        if (playerShield != null)
            finalDamage = playerShield.ProcessIncomingDamage(damage);

        if (finalDamage > 0)
            playerHealth.TakeDamage(finalDamage);
    }

    private void ActivateShield(float duration)
    {
        if (enemyShield != null)
        {
            enemyShield.duration = duration;
            enemyShield.Activate();
            if (animator != null)
                animator.SetTrigger("Block");
        }
        Debug.Log($"Враг активирует щит на {duration}с");
    }
}