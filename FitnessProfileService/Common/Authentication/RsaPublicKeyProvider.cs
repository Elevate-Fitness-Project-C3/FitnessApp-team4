using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace FitnessProfileService.Common.Authentication
{
    public sealed class RsaPublicKeyProvider : IDisposable
    {
        private readonly RSA _rsa;

        public RsaSecurityKey ValidationKey { get; }

        public RsaPublicKeyProvider(IOptions<RsaKeyOptions> options)
        {

            ArgumentNullException.ThrowIfNull(options);

            var keyPath = options.Value.PublicKeyPath;

            ArgumentException.ThrowIfNullOrWhiteSpace(keyPath);


            if (!File.Exists(keyPath))
            {
                throw new FileNotFoundException("The RSA public key file was not found.", keyPath);
            }

            _rsa = RSA.Create();

            try
            {
                _rsa.ImportFromPem(File.ReadAllText(keyPath));

                if (_rsa.KeySize < 2048)
                {
                    throw new InvalidOperationException("The RSA key size must be at least 2048 bits.");

                }

                var keyId = Base64UrlEncoder.Encode(SHA256.HashData(_rsa.ExportSubjectPublicKeyInfo()));

                ValidationKey = new RsaSecurityKey(_rsa)
                {
                    KeyId = keyId
                };

            }
            catch
            {
                _rsa.Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            _rsa.Dispose();
        }
    }
}
