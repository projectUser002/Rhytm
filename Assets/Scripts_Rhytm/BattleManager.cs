using UnityEngine;
using UnityEngine.Events;

public class BattleManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Health enemyHealth;
    [SerializeField] private RhythmConductor conductor;
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private TMPro.TextMeshProUGUI resultsText; 

    public UnityEvent OnBattleEnd;

    private bool battleEnded = false;

    private void Start()
    {
        if (playerHealth != null)
            playerHealth.OnDeath.AddListener(OnPlayerDeath);
        if (enemyHealth != null)
            enemyHealth.OnDeath.AddListener(OnEnemyDeath);
    }

    private void Update()
    {
        if (battleEnded) return;

        if (conductor != null && !conductor.IsPlaying && !battleEnded)
        {
            EndBattle("Музыка закончилась!");
        }
    }

    private void OnPlayerDeath()
    {
        EndBattle("Враг победил!");
    }

    private void OnEnemyDeath()
    {
        EndBattle("Игрок победил!");
    }

    private void EndBattle(string message)
    {
        

        conductor?.StopMusic();
        Time.timeScale = 0f;


        if (resultsText != null)
            resultsText.text = "Бой окончен: " + message;

        if (battleEnded) return;
        battleEnded = true;
        OnBattleEnd?.Invoke();
        Debug.Log("Бой окончен: " + message);
    }

    public void RestartBattle()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}