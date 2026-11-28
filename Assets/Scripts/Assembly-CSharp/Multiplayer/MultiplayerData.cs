using System.Collections.Generic;
using UnityEngine;

namespace Multiplayer
{
	public class MultiplayerData
	{
		public string name;

		public string icon;

		public string leader;

		public int leaderLevel;

		public int trophies;

		public bool rename;

		public MultiplayerData(Dictionary<string, object> dict)
		{
			name = dict["name"].ToString();
			icon = dict["icon"].ToString();
			leader = dict["leader"].ToString();
			leaderLevel = TFUtils.LoadInt(dict, "level");
			trophies = TFUtils.LoadInt(dict, "trophies");
			UnityEngine.Debug.Log("MultiplayerData Done");
		}
	}
}
