using System.Collections.Generic;

public sealed class FBAppRequestsFilterGroup : Dictionary<string, object>
{
	public FBAppRequestsFilterGroup(string name, List<string> user_ids)
	{
		base["name"] = name;
		base["user_ids"] = user_ids;
	}
}
