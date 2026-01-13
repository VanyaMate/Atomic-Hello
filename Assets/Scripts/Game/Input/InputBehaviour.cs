using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game.Input
{
    public class InputBehaviour : IEntityInit, IEntityTick
    {
        private IVariable<Vector3> _direction;
        
        public void Init(IEntity entity)
        {
            _direction = entity.GetDirection();
        }

        public void Tick(IEntity entity, float deltaTime)
        {
            float x = UnityEngine.Input.GetAxis("Horizontal");
            float z = UnityEngine.Input.GetAxis("Vertical");
            
            _direction.Value = new Vector3(x, 0, z);
        }
    }
}