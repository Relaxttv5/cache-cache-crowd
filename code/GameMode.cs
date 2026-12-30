using Sandbox;

namespace CacheCacheCrowd
{
	/// <summary>
	/// Composant principal du mode de jeu, attache a la scene.
	/// Il orchestre les manches via le RoundManager et cree la foule de PNJ IA.
	/// </summary>
	[Group( "Cache Cache Crowd" )]
	[Title( "Game Mode" )]
	public sealed class GameMode : Component
	{
		[Property]
		public int MaxPlayers { get; set; } = 8;

		[Property]
		public int RoundsToWin { get; set; } = 3;

		[Property, Range( 10, 200 )]
		public int CrowdSize { get; set; } = 80;

		[Property]
		public GameObject CrowdPrefab { get; set; }

		protected override void OnStart()
		{
			base.OnStart();

			// Instancie le gestionnaire de manches une seule fois si absent.
			if ( Scene.GetComponent<RoundManager>() is null )
			{
				var go = new GameObject( true, "RoundManager" );
				go.Components.Create<RoundManager>();
			}

			SpawnCrowd();
		}

		/// <summary>
		/// Genere la foule de PNJ IA qui sert de decor / de cachette.
		/// </summary>
		private void SpawnCrowd()
		{
			if ( CrowdPrefab is null )
				return;

			for ( int i = 0; i < CrowdSize; i++ )
			{
				var npc = CrowdPrefab.Clone();
				npc.Transform.Position = CrowdSpawner.GetRandomSpawn( Scene );

				var ai = npc.Components.Get<CrowdAI>();
				ai?.Randomize();
			}
		}
	}
}
