namespace FitnessProfileService.Common.Authentication
{
    public sealed class RsaKeyOptions
    {
        public const string SectionName = "RsaKeys";

        public string PublicKeyPath { get; init; } = string.Empty;
    }
}
