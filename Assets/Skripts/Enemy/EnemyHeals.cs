namespace Assets.Skripts.Enemy
{
    using UnityEngine;
    public class EnemyHeals : MonoBehaviour
    {
        [SerializeField] private int _maxHits = 2;
        private int _currentHits = 0;
        public void ReceiveHit()
        {
            _currentHits++;

            if (_currentHits >= _maxHits)
            {
                Destroy(gameObject, 0.3f);
            }
        }
    }
}
