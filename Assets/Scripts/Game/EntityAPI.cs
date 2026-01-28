/**
* Code generation. Don't modify! 
**/

using Atomic.Entities;
using static Atomic.Entities.EntityNames;
using System.Runtime.CompilerServices;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using Atomic.Elements;

namespace Game
{
#if UNITY_EDITOR
	[InitializeOnLoad]
#endif
	public static class EntityAPI
	{
		///Values
		public static readonly int Position; // IVariable<Vector3>
		public static readonly int Direction; // IVariable<Vector3>
		public static readonly int Speed; // IValue<float>
		public static readonly int Target; // IValue<IEntity>

		static EntityAPI()
		{
			//Values
			Position = NameToId(nameof(Position));
			Direction = NameToId(nameof(Direction));
			Speed = NameToId(nameof(Speed));
			Target = NameToId(nameof(Target));
		}


		///Value Extensions

		#region Position

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IVariable<Vector3> GetPosition(this IEntity entity) => entity.GetValue<IVariable<Vector3>>(Position);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetPosition(this IEntity entity, out IVariable<Vector3> value) => entity.TryGetValue(Position, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddPosition(this IEntity entity, IVariable<Vector3> value) => entity.AddValue(Position, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasPosition(this IEntity entity) => entity.HasValue(Position);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelPosition(this IEntity entity) => entity.DelValue(Position);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetPosition(this IEntity entity, IVariable<Vector3> value) => entity.SetValue(Position, value);

		#endregion

		#region Direction

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IVariable<Vector3> GetDirection(this IEntity entity) => entity.GetValue<IVariable<Vector3>>(Direction);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetDirection(this IEntity entity, out IVariable<Vector3> value) => entity.TryGetValue(Direction, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddDirection(this IEntity entity, IVariable<Vector3> value) => entity.AddValue(Direction, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasDirection(this IEntity entity) => entity.HasValue(Direction);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelDirection(this IEntity entity) => entity.DelValue(Direction);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetDirection(this IEntity entity, IVariable<Vector3> value) => entity.SetValue(Direction, value);

		#endregion

		#region Speed

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IValue<float> GetSpeed(this IEntity entity) => entity.GetValue<IValue<float>>(Speed);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetSpeed(this IEntity entity, out IValue<float> value) => entity.TryGetValue(Speed, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddSpeed(this IEntity entity, IValue<float> value) => entity.AddValue(Speed, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasSpeed(this IEntity entity) => entity.HasValue(Speed);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelSpeed(this IEntity entity) => entity.DelValue(Speed);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetSpeed(this IEntity entity, IValue<float> value) => entity.SetValue(Speed, value);

		#endregion

		#region Target

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IValue<IEntity> GetTarget(this IEntity entity) => entity.GetValue<IValue<IEntity>>(Target);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TryGetTarget(this IEntity entity, out IValue<IEntity> value) => entity.TryGetValue(Target, out value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void AddTarget(this IEntity entity, IValue<IEntity> value) => entity.AddValue(Target, value);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool HasTarget(this IEntity entity) => entity.HasValue(Target);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool DelTarget(this IEntity entity) => entity.DelValue(Target);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void SetTarget(this IEntity entity, IValue<IEntity> value) => entity.SetValue(Target, value);

		#endregion
    }
}
