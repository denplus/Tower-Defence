using UnityEngine;

namespace Scripts.View.GamePlay.Health
{
    public class HealthUnitComponent : MonoBehaviour
    {
        [SerializeField] private Renderer _rend;

        private readonly int _fillID = Shader.PropertyToID("_Fill");

        private MaterialPropertyBlock _mpb;
        private int _currentHealth;
        private int _maxHealth;

        private void Awake() => 
            _mpb = new MaterialPropertyBlock();

        public void Init(int maxHealth)
        {
            _maxHealth = maxHealth;
            _currentHealth = maxHealth;
            FillBar();
        }

        public bool TryReduceHealth(int amount)
        {
            _currentHealth -= amount;
            if (_currentHealth <= 0)
                return true;

            FillBar();
            return false;
        }

        private void FillBar()
        {
            _rend.GetPropertyBlock(_mpb);
            _mpb.SetFloat(_fillID, _currentHealth / (float)_maxHealth);
            _rend.SetPropertyBlock(_mpb);
        }
    }
}