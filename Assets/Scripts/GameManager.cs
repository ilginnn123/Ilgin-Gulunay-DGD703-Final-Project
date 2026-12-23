using UnityEngine;
using DG.Tweening;

public class GameManager : MonoBehaviour
{
    [Header("Rules")]
    [SerializeField] private int candiesToWin = 20;
    [SerializeField] private int pointsPerCandy = 10;
    [SerializeField] private int pointsPerBomb = 20;
    [SerializeField] private int startLives = 3;
    [SerializeField] private float roundTime = 60f;

    [Header("Scene")]
    [SerializeField] private PlayerController player;
    [SerializeField] private GameHud hud;
    [SerializeField] private GameOverPanel gameOverPanel;
    [SerializeField] private WorldEffects effects;
    [SerializeField] private ComboMeter combo;
    [SerializeField] private SugarRushEffect rushEffect;

    private int score;
    private int candies;
    private int lives;
    private int lastSecond;
    private float timeLeft;
    private bool hasStarted;

    public static GameManager Instance { get; private set; }

    public bool IsPaused { get; private set; }
    public bool HasEnded { get; private set; }
    public bool IsRush => combo.IsRush;
    public bool IsPlaying => hasStarted && !HasEnded && !IsPaused;
    public bool CanPause => !HasEnded;
    public float Progress => Mathf.Max(1f - timeLeft / roundTime, (float)candies / candiesToWin);

    private void Awake()
    {
        Instance = this;
        DOTween.SetTweensCapacity(500, 125);
        Time.timeScale = 1f;
        lives = startLives;
        timeLeft = roundTime;
        lastSecond = Mathf.CeilToInt(roundTime);
    }

    private void Start()
    {
        hud.Setup(candiesToWin, startLives, lastSecond);
        hud.PlayCountdown(() => hasStarted = true);
    }

    private void Update()
    {
        if (!IsPlaying) return;

        hud.SetRush(combo.Charge, combo.IsRush);
        hud.SetFullness(player.Fullness, player.CanBurst);
        if (combo.IsRush)
        {
            // The clock waits while the Sugar Rush is running.
            if (combo.Tick(Time.deltaTime)) EndRush();
            return;
        }

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        int second = Mathf.CeilToInt(timeLeft);
        if (second != lastSecond)
        {
            lastSecond = second;
            hud.SetTime(second);
        }
        if (timeLeft <= 0f) EndGame(false);
    }

    public void CollectCandy(Vector3 position, Color color)
    {
        bool wasRush = combo.IsRush;
        bool startsRush = combo.AddCatch();
        int points = pointsPerCandy * combo.Multiplier;
        score += points;
        // Candy caught in a Sugar Rush is bonus score, it does not fill the goal.
        if (!wasRush) candies++;

        AudioManager.Play(Sfx.Collect, 1f + Mathf.Min(combo.Combo, 10) * 0.05f);
        player.OnCandy(!wasRush);
        effects.PlayCollect(position, color, "+" + points);
        hud.SetScore(score, candies);
        hud.SetCombo(combo.Combo, combo.Multiplier);

        if (candies >= candiesToWin) EndGame(true);
        else if (startsRush) StartRush();
        else if (!wasRush && candies % 5 == 0) hud.ShowPraise();
    }

    public void MissCandy()
    {
        if (!IsPlaying || combo.IsRush) return;
        if (combo.Break(false)) AudioManager.Play(Sfx.Miss);
        hud.SetCombo(0, 1);
    }

    public void HitBomb(Vector3 position)
    {
        lives--;
        combo.Break(true);
        AudioManager.Play(Sfx.Bomb);
        player.OnBomb();
        effects.PlayExplosion(position);
        hud.SetLives(lives);
        hud.SetCombo(0, 1);

        if (lives <= 0) EndGame(false);
    }

    public void BurstJelly(Vector3 position, float radius)
    {
        AudioManager.Play(Sfx.Burst);
        effects.PlayJellyBurst(position, radius);
        foreach (Vector3 bomb in FallingItem.ClearBombs(position, radius))
        {
            score += pointsPerBomb;
            effects.PlayBombPop(bomb, "+" + pointsPerBomb);
        }
        hud.SetScore(score, candies);
    }

    private void StartRush()
    {
        AudioManager.Play(Sfx.Rush);
        AudioManager.SetMusicSpeed(1.18f);
        FallingItem.ClearBombs(Vector3.zero, 100f);
        rushEffect.Play();
        hud.ShowRushMessage();
    }

    private void EndRush()
    {
        AudioManager.SetMusicSpeed(1f);
        rushEffect.Stop();
        FallingItem.ClearAll();
        hud.SetScore(score, candies);
    }

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioManager.DuckMusic(paused);
    }

    private void EndGame(bool won)
    {
        HasEnded = true;
        AudioManager.SetMusicSpeed(1f);
        player.OnGameEnd(won);
        AudioManager.DuckMusic(true);
        DOVirtual.DelayedCall(0.9f, () => gameOverPanel.Show(won, score, candies, candiesToWin, combo.BestCombo, lives))
            .SetLink(gameObject);
    }
}
