using System;
using System.Security.Cryptography;
using System.Text;

namespace BrainwareToIdpConverter.Utilities
{
    public static class DeterministicIdGenerator
    {
        // RFC 4122 Appendix C: DNS namespace UUID (standard for name-based UUID generation)
        private static readonly Guid NamespaceGuid = new Guid("6ba7b810-9dad-11d1-80b4-00c04fd430c8");

        /// <summary>
        /// Generate a deterministic GUID based on input string using UUID v5 algorithm
        /// </summary>
        public static string GenerateId(string projectName, string context, string itemName)
        {
            string seed = $"{projectName}:{context}:{itemName}";
            return GenerateDeterministicGuid(seed);
        }

        /// <summary>
        /// Generate deterministic GUID using SHA1 hash (UUID v5 approach)
        /// </summary>
        private static string GenerateDeterministicGuid(string input)
        {
            // Combine namespace GUID with input string
            byte[] namespaceBytes = NamespaceGuid.ToByteArray();
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);

            byte[] combined = new byte[namespaceBytes.Length + inputBytes.Length];
            Buffer.BlockCopy(namespaceBytes, 0, combined, 0, namespaceBytes.Length);
            Buffer.BlockCopy(inputBytes, 0, combined, namespaceBytes.Length, inputBytes.Length);

            // Compute SHA1 hash
            using (var sha1 = SHA1.Create())
            {
                byte[] hash = sha1.ComputeHash(combined);

                // Take first 16 bytes for GUID
                byte[] guidBytes = new byte[16];
                Array.Copy(hash, 0, guidBytes, 0, 16);

                // Set version (5) and variant bits per RFC 4122
                guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50); // Version 5
                guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80); // Variant

                Guid guid = new Guid(guidBytes);
                return guid.ToString();
            }
        }

        /// <summary>
        /// Generate project key from project name (lowercase with hyphens)
        /// </summary>
        public static string GenerateProjectKey(string projectName)
        {
            string key = projectName.ToLower().Replace(" ", "-").Replace("_", "-");
            // Add deterministic suffix for uniqueness
            string suffix = GenerateDeterministicGuid(projectName).Substring(0, 5);
            return $"{key}-{suffix}";
        }
    }
}
