using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace FullLite
{
    public static class HashUtility
    {
        public static string ComputeFileMd5(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                return string.Empty;
            }

            using (var t_md5 = MD5.Create())
            using (var t_stream = File.OpenRead(filePath))
            {
                var t_hash = t_md5.ComputeHash(t_stream);
                var t_builder = new StringBuilder(t_hash.Length * 2);
                for (int i = 0; i < t_hash.Length; i++)
                {
                    t_builder.Append(t_hash[i].ToString("x2"));
                }

                return t_builder.ToString();
            }
        }
    }
}
