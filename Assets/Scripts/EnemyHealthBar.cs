using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Serialization;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Image primaryBar; // instant bar
    [SerializeField] private Image secondaryBar; // delayed bar
    
    [SerializeField] private float maxHealth = 100f; // total hp
    [Range(0.1f, 1)]
    [SerializeField] private float timeToDrain = 0.2f; // how long the second bar is delayed

    private float _ghostHealth; // previous hp of delayed bar
    private float _nextHealth; // used for interpolation
    private float _currentHealth; // actual hp
    private float _currentRegenTime = 0;
    private float _currentDrainTime = 0;
    
    private float PercentHealth => _currentHealth / maxHealth;
    private float _regenRate = 5; // how fast regen is per second
    private bool _isDamage; // determines if is in damage or regen mode
    
    public void TakeDamage() // takes care of instant change in hp ui
    {
        _isDamage = true; // enters damage mode
        _currentHealth -= 50; // no. of damage taken
        primaryBar.fillAmount = PercentHealth; // updates hp ui to new no. of health
        _currentDrainTime = 0; // resets timer for ghost bar

        if (_currentHealth <= 0)
        {
            EnemyPath enemy = GetComponentInParent<EnemyPath>();
            enemy.Die();
        }

    }

    private void Regenerate()
    {
        _isDamage = false;
        var percent = _currentHealth / maxHealth; // get percent of current health
        var timeLeftToRegen = percent * _regenRate; // get how much they get back to full health
        
        _nextHealth = Mathf.Lerp(_currentHealth, maxHealth, _currentRegenTime); 
        primaryBar.fillAmount = _nextHealth/maxHealth; 
        _currentRegenTime += Time.deltaTime; // smoothly fills hp bar
        if (_nextHealth >= maxHealth) // checking if full health
        {
            _currentRegenTime = 0; // resets time
            _isDamage = true; // goes back to damage mode
            _nextHealth = maxHealth;
            _currentHealth = maxHealth; // sets current health to new max health
        }
    }
    void Start()
    { // sets everything to full health at start
        _ghostHealth = maxHealth;
        _currentHealth = maxHealth;
        _nextHealth = maxHealth;
    }

    void Update()
    {
        if (primaryBar == null || secondaryBar == null) return;
        
        // decide whether to damage or regen
        if (_isDamage)
        {
            Damage();
        }
        else
        {
            Regenerate();
        }
    }

    private void Damage() // takes care of delayed trail in hp ui after take damage (only runs if isDamage = true)
    {
        if (Mathf.Abs(_ghostHealth - _currentHealth) > 0.01f) // check if ghost bar is still delayed
        {
            _nextHealth = Mathf.Lerp(_ghostHealth, _currentHealth, _currentDrainTime);
            secondaryBar.fillAmount = _nextHealth / maxHealth; // smoothly matches ghost bar to current hp
            _currentDrainTime += Time.deltaTime;
            if (_currentDrainTime >= timeToDrain)
            {
                _nextHealth = _currentHealth;
                _ghostHealth = _currentHealth;
            }
        }
    }
}
