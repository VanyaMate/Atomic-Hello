using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game.Movement
{
    public sealed class MovementBehaviour : IEntityInit, IEntityTick
    {
        private IVariable<Vector3> _position;
        private IValue<Vector3> _direction;
        private IValue<float> _speed;
        
        public void Init(IEntity entity)
        {
            _position = entity.GetPosition();
            _direction = entity.GetDirection();
            _speed = entity.GetSpeed();
        }

        public void Tick(IEntity entity, float deltaTime)
        {
            _position.Value += _direction.Value * _speed.Value * deltaTime;
        }
    }
}