using UnityEngine;
    public class PlayerRaycastContains : IRaycastContains
    {
        private Transform _raycastStart;
        private float _rayDistance;
        private float _rayDistanceRight;
        private LayerMask _groundLayerMask;
        private LayerMask _enemyLayerMask;

        public PlayerRaycastContains(Transform rayStart, float groundDist, float enemyDist, LayerMask groundMask, LayerMask enemyMask)
        {
            _raycastStart = rayStart;
            _rayDistance = groundDist;
            _rayDistanceRight = enemyDist;
            _groundLayerMask = groundMask;
            _enemyLayerMask = enemyMask;
        }
        public bool IsGrounded()
        {
            RaycastHit2D hit = Physics2D.Raycast(
                _raycastStart.position,
                Vector2.down,
                _rayDistance,
                _groundLayerMask);
            return hit.collider != null;
        }
        public bool IsEnemyHit(Vector2 direction,out RaycastHit2D hit)
        {
            hit = Physics2D.Raycast(_raycastStart.position,
                direction,
                _rayDistanceRight,
                _enemyLayerMask);
            return hit.collider != null && hit.collider.CompareTag("Enemy");
        }
    }