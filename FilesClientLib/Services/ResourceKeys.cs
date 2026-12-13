namespace IKP.Client.Files.Services
{
    /// <summary>
    /// The keys of the resources of the clients in the storage of the server.
    /// </summary>
    public static class ResourceKeys
    {
        /// <summary>
        /// Gets the prefix of the resources that are shared by all the clients.
        /// </summary>
        public const string Common = "Clients/Common/Resources";

        /// <summary>
        /// Gets the prefix of the resources of the HR client.
        /// </summary>
        public const string HrClient = "Clients/HRClient/Resources";

        /// <summary>
        /// Builds the key of an icon of the common resources.
        /// </summary>
        /// <param name="name">The name of the icon.</param>
        /// <returns>The key of the resource.</returns>
        public static string CommonIcon(string name) => $"{Common}/Icons/{name}";

        /// <summary>
        /// Builds the key of an animation of the common resources.
        /// </summary>
        /// <param name="name">The name of the animation.</param>
        /// <returns>The key of the resource.</returns>
        public static string CommonLottie(string name) => $"{Common}/Lotties/{name}";

        /// <summary>
        /// Builds the key of a language package of the common resources.
        /// </summary>
        /// <param name="language">The code of the language.</param>
        /// <returns>The key of the resource.</returns>
        public static string CommonLanguagePackage(string language) => $"{Common}/Localization/{language}.json";

        /// <summary>
        /// Builds the key of a template of a report of the HR client.
        /// </summary>
        /// <param name="name">The name of the template.</param>
        /// <returns>The key of the resource.</returns>
        public static string HrReport(string name) => $"{HrClient}/Resources/Reports/{name}.frx";
    }
}
