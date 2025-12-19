using UnityEngine;

namespace Scripts.View.GamePlay.Health
{
    public class HealthUnitMono : MonoBehaviour
    {
        [SerializeField] private Renderer _rend;

        private readonly int _fillID = Shader.PropertyToID("_Fill");

        private MaterialPropertyBlock mpb;
        private int _currentHealth;
        private int _maxHealth;

        public void Init(int maxHealth)
        {
            _maxHealth = maxHealth;
            _currentHealth = maxHealth;
            mpb = new MaterialPropertyBlock();
        }

        public bool TryReduceHealth(int amount)
        {
            _currentHealth -= amount;
            if (_currentHealth < 0)
                return false;

            _rend.GetPropertyBlock(mpb);
            mpb.SetFloat(_fillID, _currentHealth / (float)_maxHealth);
            _rend.SetPropertyBlock(mpb);

            return true;
        }
    }
}