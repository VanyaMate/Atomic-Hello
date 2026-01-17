using Atomic.Entities;

namespace Game.Movement
{
    public class FollowBehaviour : IEntityTick
    {
        public void Tick(IEntity entity, float deltaTime)
        {
            entity.GetDirection().Value = (entity.GetTarget().Value.GetPosition().Value - entity.GetPosition().Value).normalized;
        }
    }
}