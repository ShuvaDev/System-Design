using System.Security.Cryptography;
using System.Text;

namespace Merkle_Proof_CLI
{
    public class HashUtils
    {
        // Hash string data
        public static string HashData(string data)
        {
            using var sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            return Convert.ToHexString(sha.ComputeHash(bytes)).ToLower();
        }

        // Hash file contents (chunked)
        public static string HashFile(string filePath)
        {
            using var sha = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            byte[] buffer = new byte[4096];
            int bytesRead;
            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                sha.TransformBlock(buffer, 0, bytesRead, null, 0);
            }
            sha.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
            return Convert.ToHexString(sha.Hash).ToLower();
        }
    }
}
