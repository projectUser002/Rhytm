using UnityEngine;

public class PlayerRhythmCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private int baseDamage = 10;
    [SerializeField] private int rhythmDamageMultiplier = 2; // урон в такт = baseDamage * multiplier
    [SerializeField] private KeyCode attackKey = KeyCode.Mouse0;
    [SerializeField] private KeyCode shieldKey = KeyCode.Mouse1;

    [Header("References")]
    [SerializeField] private Health enemyHealth;
    [SerializeField] private Shield enemyShield;
    [SerializeField] private Shield playerShield;
    [SerializeField] private Animator animator;
    [SerializeField] private RhythmConductor conductor;

    private void Start()
    {
        if (conductor == null)
            conductor = FindObjectOfType<RhythmConductor>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(attackKey))
        {
            PerformAttack();
        }

        if (Input.GetKeyDown(shieldKey))
        {
            if (playerShield != null)
            {
                playerShield.Activate();
                animator.SetTrigger("Block");
            }
        }
    }

    private void PerformAttack()
    {
        

        bool isInRhythm = conductor != null && conductor.IsInBeatWindow();
        if (animator != null)
            if(isInRhythm)
                animator.SetTrigger("Attack");
            else
                animator.SetTrigger("Attack2");
        int finalDamage = isInRhythm ? baseDamage * rhythmDamageMultiplier : baseDamage;

        Debug.Log($"Игрок атакует! В такт: {isInRhythm}, урон: {finalDamage}");

        if (enemyHealth != null && !enemyHealth.IsDead)
        {
            int damageToDeal = finalDamage;
            if (enemyShield != null)
                damageToDeal = enemyShield.ProcessIncomingDamage(damageToDeal);
            
            if (damageToDeal > 0)
                enemyHealth.TakeDamage(damageToDeal);
        }
    }
}