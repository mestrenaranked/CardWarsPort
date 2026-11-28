using System;

namespace Prime31
{
	public static class Utils
	{
		private static Random _random;

		public static void logObject(object obj)
		{
			string json = Json.encode(obj);
			prettyPrintJson(json);
		}

		public static void prettyPrintJson(string json)
		{
			string value = string.Empty;
			if (json != null)
			{
				value = JsonFormatter.prettyPrint(json);
			}
			try
			{
			}
			catch (Exception)
			{
				Console.WriteLine(value);
			}
		}
	}
}
