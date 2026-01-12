using System;
using System.Security.Cryptography;
using System.Text;

namespace SoundSystem.Areas.Admin.Controllers.Helper
{
	public class CryptographyHelper
	{
		public static Guid GetHashString(string value)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(value);

			MD5CryptoServiceProvider CSP = new MD5CryptoServiceProvider();

			byte[] byteHash = CSP.ComputeHash(bytes);

			string hash = string.Empty;

			foreach (byte b in byteHash)
				hash += string.Format("{0:x2}", b);

			return new Guid(hash);
		}
	}
}