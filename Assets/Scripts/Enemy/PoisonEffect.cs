using UnityEngine;

public class PoisonEffect
{
    private Player _target; // target to be poisoned
    private int _damagePerTrick; // damage per second
    private float _duration; // total duration of the poison effect (time to effect start- end)
    private float _tickRate = 1f; // Frequency of blood reduction (every 1 second)
    private float _nextTickTime; // Next time to reduce blood

    public bool IsActive => _duration > 0;

    public PoisonEffect(Player target, int damagePerTrick, float duration)
    {
        _target = target;
        _damagePerTrick = damagePerTrick;
        _duration = duration;

        // give Tick 1st time after 1 second
        _nextTickTime = Time.time + _tickRate;
    }

    public void Tick()
    {
        // 1. if poison end, return(stop)
        if (!IsActive) return;
        // 2. Reduces the remaining duration of poison in every frame.
        _duration -= Time.deltaTime;
        // 3. Check if it's time to reduce blood flow
        if (Time.time >= _nextTickTime)
        {
            // 4. Take damage
            _target.TakeDamage(_damagePerTrick);
            // 5. Set the time for the next 'Tick' (counting from the current time + 'Tick' rate)
            _nextTickTime = Time.time + _tickRate;
        }
    }
}
