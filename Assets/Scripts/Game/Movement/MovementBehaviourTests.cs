using Atomic.Elements;
using Atomic.Entities;
using NUnit.Framework;
using UnityEngine;

namespace Game.Movement
{
    public sealed class MovementBehaviourTests
    {
        private Entity _entity;
        
        [SetUp]
        public void SetUp()
        {
            _entity = new Entity();
            _entity.AddPosition(new Variable<Vector3>(Vector3.zero));
            _entity.AddDirection(new Variable<Vector3>(Vector3.forward));
            _entity.AddSpeed(new Variable<float>(1));
            
            _entity.AddBehaviour<MovementBehaviour>();
            
            _entity.Init();
            _entity.Enable();
        }

        [Test]
        public void MoveDirectionNotZero()
        {
            _entity.Tick(0.1f);
            Assert.AreEqual(new Vector3(0, 0, .1f), _entity.GetPosition().Value);
        }
    }
}