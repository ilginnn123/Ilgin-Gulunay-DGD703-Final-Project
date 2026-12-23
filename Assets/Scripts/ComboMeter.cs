using UnityEngine;

// Counts catches in a row and charges the Sugar Rush.
public class ComboMeter : MonoBehaviour
{
    [SerializeField] private int catchesForDouble = 3;
    [SerializeField] private int catchesForTriple = 6;
    [SerializeField] private int catchesForRush = 7;
    [SerializeField] private float rushDuration = 5f;

    private float rushTimer;
    private float charge;

    public int Combo { get; private set; }
    public int BestCombo { get; private set; }
    public bool IsRush => rushTimer > 0f;
    public float Charge => IsRush ? rushTimer / rushDuration : Mathf.Clamp01(charge / catchesForRush);

    public int Multiplier
    {
        get
        {
            int multiplier = Combo >= catchesForTriple ? 3 : Combo >= catchesForDouble ? 2 : 1;
            return IsRush ? multiplier * 2 : multiplier;
        }
    }

    // Returns true when this catch starts a Sugar Rush.
    public bool AddCatch()
    {
        Combo++;
        BestCombo = Mathf.Max(BestCombo, Combo);
        if (IsRush) return false;

        charge++;
        if (charge < catchesForRush) return false;
        charge = 0f;
        rushTimer = rushDuration;
        return true;
    }

    // Returns true when a real combo was lost.
    public bool Break(bool loseCharge)
    {
        if (loseCharge) charge *= 0.5f;
        bool hadCombo = Combo >= catchesForDouble;
        Combo = 0;
        return hadCombo;
    }

    // Returns true in the frame the rush ends.
    public bool Tick(float deltaTime)
    {
        if (!IsRush) return false;
        rushTimer -= deltaTime;
        return rushTimer <= 0f;
    }
}
