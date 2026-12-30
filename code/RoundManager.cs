using Sandbox;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CacheCacheCrowd
{
	/// <summary>
	/// Machine a etats des manches :
	///  - Lobby      : attente des joueurs
	///  - Hiding     : les cacheurs choisissent un deguisement et se fondent dans la foule
	///  - Seeking    : le chercheur (vue de dessus) clique pour denoncer des suspects
	///  - RoundEnd   : resolution + score
	///  - GameEnd    : un joueur a atteint le nombre de manches requises
	/// </summary>
	public sealed class RoundManager : Component
	{
		public enum Phase { Lobby, Hiding, Seeking, RoundEnd, GameEnd }

		public Phase CurrentPhase { get; private set; } = Phase.Lobby;

		private Dictionary<Guid, int> _scores = new();
		private readonly List<PlayerController> _hiders = new();
		private PlayerController _seeker;

		[Property] public float HidingDuration { get; set; } = 15f;
		[Property] public float SeekingDuration { get; set; } = 60f;
		[Property] public int RoundsToWin { get; set; } = 3;

		private TimeUntil _timer;
		private int _round = 0;

		protected override void OnUpdate()
		{
			TickState();
		}

		private void TickState()
		{
			switch ( CurrentPhase )
			{
				case Phase.Hiding when _timer:
					StartSeeking();
					break;
				case Phase.Seeking when _timer:
					EndRound();
					break;
			}
		}

		public void StartRound()
		{
			var players = Scene.GetAllComponents<PlayerController>().ToList();
			if ( players.Count == 0 )
				return;

			_round++;
			_hiders.Clear();
			_hiders.AddRange( players );

			// Rotation du chercheur : chaque manche, un joueur different.
			_seeker = players[(_round - 1) % players.Count];
			_hiders.Remove( _seeker );

			foreach ( var p in players )
				p.AssignRole( p == _seeker ? PlayerRole.Seeker : PlayerRole.Hider );

			CurrentPhase = Phase.Hiding;
			_timer = HidingDuration;
		}

		private void StartSeeking()
		{
			CurrentPhase = Phase.Seeking;
			_timer = SeekingDuration;
		}

		private void EndRound()
		{
			// Logique de score : si le chercheur a trouve tous les cacheurs, il gagne.
			CurrentPhase = Phase.RoundEnd;

			if ( _seeker is not null && _hiders.All( h => h.IsCaught ) )
				AddScore( _seeker );
			else
				foreach ( var h in _hiders.Where( h => !h.IsCaught ) )
					AddScore( h );

			// Condition de fin de partie.
			if ( _scores.Values.Any( v => v >= RoundsToWin ) )
				CurrentPhase = Phase.GameEnd;
		}

		public void AddScore( PlayerController p )
		{
			_scores.TryGetValue( p.Network.OwnerId, out var s );
			_scores[p.Network.OwnerId] = s + 1;
		}

		public int GetScore( Guid id ) => _scores.TryGetValue( id, out var s ) ? s : 0;
	}
}
