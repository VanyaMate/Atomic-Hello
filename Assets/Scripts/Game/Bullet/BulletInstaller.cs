using Atomic.Elements;
using Atomic.Entities;
using Game.Movement;
using UnityEngine;

namespace Game.Bullet
{
    public sealed class BulletInstaller : SceneEntityInstaller
    {
        [SerializeField] private SceneEntity _targetEntity;
        [SerializeField] private Transform _transform;
        [SerializeField] private Variable<Vector3> _direction;
        [SerializeField] private Const<float> _speed;
        
        public override void Install(IEntity entity)
        {
            entity.AddPosition(new InlineVariable<Vector3>(
                () => _transform.position, 
                (value) => _transform.position = value
            ));
            entity.AddDirection(_direction);
            entity.AddSpeed(_speed);
            entity.AddTarget(new Const<IEntity>(_targetEntity));
            
            entity.AddBehaviour<MovementBehaviour>();
            entity.AddBehaviour<FollowBehaviour>();
        }
    }
}
