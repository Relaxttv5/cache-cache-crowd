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

		/// <summary>
		/// Prefab de PNJ. Si vide, des PNJ "placeholder" (boites colorees) sont crees.
		/// </summary>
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
			for ( int i = 0; i < CrowdSize; i++ )
			{
				var npc = CrowdPrefab is not null ? CrowdPrefab.Clone() : CreatePlaceholderNpc();

				npc.Transform.Position = CrowdSpawner.GetRandomSpawn( Scene );

				var ai = npc.Components.Get<CrowdAI>();
				if ( ai is null )
					ai = npc.Components.Create<CrowdAI>();

				ai.Randomize();
			}
		}

		/// <summary>
		/// PNJ temporaire : un simple cube colore, en attendant un vrai modele.
		/// </summary>
		private GameObject CreatePlaceholderNpc()
		{
			var npc = new GameObject( true, "PNJ" );

			var renderer = npc.Components.Create<ModelRenderer>();
			renderer.Model = "models/dev/box.vmdl";
			renderer.Tint = new Color( Game.Random.Float( 0.4f, 1f ), Game.Random.Float( 0.4f, 1f ), Game.Random.Float( 0.4f, 1f ) );

			// Un cube de 50 unites, reduit pour ressembler a un personne vue de dessus.
			npc.Transform.Scale = new Vector3( 0.35f, 0.35f, 0.7f );

			return npc;
		}
	}
}
