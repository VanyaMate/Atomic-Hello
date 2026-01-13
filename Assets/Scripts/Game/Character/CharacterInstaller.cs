using Atomic.Elements;
using Atomic.Entities;
using Game.Input;
using Game.Movement;
using UnityEngine;

namespace Game.Character
{
    public sealed class CharacterInstaller : SceneEntityInstaller
    {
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
            
            entity.AddBehaviour<MovementBehaviour>();
            entity.AddBehaviour<InputBehaviour>();
        }
    }
}