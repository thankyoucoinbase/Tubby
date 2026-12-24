using System.Collections.Generic;

namespace Photon.Pun.Demo.Shared
{
	public static class DocLinks
	{
		public enum DocTypes
		{
			Doc = 0,
			Api = 1
		}

		public enum Products
		{
			OnPremise = 0,
			Realtime = 1,
			Pun = 2,
			Chat = 3,
			Voice = 4,
			Bolt = 5,
			Quantum = 6
		}

		public enum Versions
		{
			Current = 0,
			V1 = 1,
			V2 = 2
		}

		public enum Languages
		{
			English = 0,
			Japanese = 1,
			Korean = 2,
			Chinese = 3
		}

		public static Versions Version;

		public static Languages Language;

		public static Products Product;

		public static string ApiUrlRoot;

		public static string DocUrlFormat;

		private static Dictionary<Products, string> ProductsFolders;

		private static Dictionary<Languages, string> ApiLanguagesFolder;

		private static Dictionary<Languages, string> DocLanguagesFolder;

		private static Dictionary<Versions, string> VersionsFolder;

		public static string GetLink(DocTypes type, string reference)
		{
			// Rebuilt from native code (token 0x0600002B, RVA 0x5765B58)
			if (type == DocTypes.Doc) {
				return DocLinks.GetDocLink(reference);
			}
			if (type != DocTypes.Api) {
				return "https://doc.photonengine.com";
			}
			return DocLinks.GetApiLink(reference);
		}

		public static string GetApiLink(string reference)
		{
			// Rebuilt from native code (token 0x0600002C, RVA 0x5765C08)
			var array = new object[4];
			var apiUrlRoot = DocLinks.ApiUrlRoot;
			array[0] = DocLinks.ApiLanguagesFolder[DocLinks.Language];
			array[1] = DocLinks.ProductsFolders[DocLinks.Product];
			array[2] = DocLinks.VersionsFolder[DocLinks.Version];
			array[3] = reference;
			return System.String.Format(apiUrlRoot, array);
		}

		public static string GetDocLink(string reference)
		{
			// Rebuilt from native code (token 0x0600002D, RVA 0x5765E20)
			var array = new object[4];
			var docUrlFormat = DocLinks.DocUrlFormat;
			array[0] = DocLinks.DocLanguagesFolder[DocLinks.Language];
			array[1] = DocLinks.ProductsFolders[DocLinks.Product];
			array[2] = DocLinks.VersionsFolder[DocLinks.Version];
			array[3] = reference;
			return System.String.Format(docUrlFormat, array);
		}
	}
}
