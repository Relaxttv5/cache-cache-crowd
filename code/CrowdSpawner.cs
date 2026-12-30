using Sandbox;

namespace CacheCacheCrowd
{
	/// <summary>
	/// Points d'apparition de la foule et des joueurs.
	/// </summary>
	public static class CrowdSpawner
	{
		public static Vector3 GetRandomSpawn( Scene scene )
		{
			// TODO: utiliser des SpawnPoints places dans la map, ou la bounding box.
			var bounds = scene.PhysicsWorld.SceneBounds;
			var x = Game.Random.Float( bounds.Mins.x, bounds.Maxs.x );
			var y = Game.Random.Float( bounds.Mins.y, bounds.Maxs.y );

			return new Vector3( x, y, 0 ); // TODO: ajuster le Z via un trace au sol.
		}
	}
}
