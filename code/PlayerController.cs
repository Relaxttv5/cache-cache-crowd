using Sandbox;

namespace CacheCacheCrowd
{
	public enum PlayerRole { Spectator, Seeker, Hider }

	/// <summary>
	/// Composant par joueur : gere les roles (chercheur / cacheur), la camera
	/// et l'etat "attrape".
	/// </summary>
	public sealed class PlayerController : Component
	{
		[Sync] public PlayerRole Role { get; set; } = PlayerRole.Spectator;
		[Sync] public bool IsCaught { get; set; }
		[Sync] public uint CostumeId { get; set; }

		/// <summary>
		/// Applique un role au joueur et configure sa camera.
		/// </summary>
		public void AssignRole( PlayerRole role )
		{
			Role = role;
			IsCaught = false;

			switch ( role )
			{
				case PlayerRole.Seeker:
					EnableTopDownCamera();
					break;
				case PlayerRole.Hider:
					EnableFollowCamera();
					break;
			}
		}

		private void EnableTopDownCamera()
		{
			var cam = Scene.GetAllComponents<CameraComponent>().FirstOrDefault();
			if ( cam is null )
					return;

			// Vue de dessus : camera orthographique orientee vers le bas.
			cam.IsOrthographic = true;
			cam.Transform.Rotation = Rotation.LookAt( Vector3.Down );
		}

		private void EnableFollowCamera()
		{
			var cam = Scene.GetAllComponents<CameraComponent>().FirstOrDefault();
			if ( cam is null )
					return;

			cam.IsOrthographic = false;
		}
	}
}
