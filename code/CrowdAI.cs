using Sandbox;

namespace CacheCacheCrowd
{
	/// <summary>
	/// PNJ IA de la foule : se deplace aleatoirement, fait des pauses,
	/// et peut imiter un joueur pour brouiller le chercheur.
	/// </summary>
	public sealed class CrowdAI : Component
	{
		[Property] public float WalkSpeed { get; set; } = 90f;
		[Property] public float PauseChance { get; set; } = 0.3f;
		[Property] public uint CostumeId { get; set; }

		private Vector3 _target;
		private TimeUntil _nextDecision;

		protected override void OnUpdate()
		{
			if ( _nextDecision )
			{
				Decide();
				_nextDecision = Game.Random.Float( 2f, 6f );
			}

			MoveTowardsTarget();
		}

		private void Decide()
		{
			// De temps en temps, on reste immobile (comme un vrai joueur qui se cache).
			if ( Game.Random.Float() < PauseChance )
			{
				_target = Transform.Position;
				return;
			}

			_target = CrowdSpawner.GetRandomSpawn( Scene );
		}

		private void MoveTowardsTarget()
		{
			var dir = (_target - Transform.Position).WithZ( 0 );
			if ( dir.Length < 10f )
				return;

			var velocity = dir.Normal * WalkSpeed;
			Transform.Position += velocity * Time.Delta;
			Transform.Rotation = Rotation.LookAt( dir.Normal );
		}

		/// <summary>Attribue un costume aleatoire au PNJ.</summary>
		public void Randomize()
		{
			CostumeId = (uint)Game.Random.Int( 0, 8 );
			_nextDecision = 0;
		}
	}
}
