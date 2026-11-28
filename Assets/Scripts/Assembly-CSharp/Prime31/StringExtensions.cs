using System.Collections.Generic;

namespace Prime31
{
	public static class StringExtensions
	{
		public static Dictionary<string, string> parseQueryString(this string self)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string[] array = null;
			string[] array2 = self.Split('?');
			array = ((array2.Length != 2) ? self.Split('&') : array2[1].Split('&'));
			string[] array3 = array;
			string[] array4 = array3;
			foreach (string text in array4)
			{
				string[] array5 = text.Split('=');
				dictionary.Add(array5[0], array5[1]);
			}
			return dictionary;
		}
	}
}
