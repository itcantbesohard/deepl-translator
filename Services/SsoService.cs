using Microsoft.Identity.Client;
using Microsoft.Identity.Client.Desktop;

namespace pplus_deepl_translator.Services
{
    public class SsoService
    {
        // These values should be replaced with your app registration values
        private const string ClientId = "6e4bdc12-*****-66d125543e32";
        private const string Authority = "https://login.microsoftonline.com/1b6d189e-*****-f5967b009fc8";
        private static readonly string[] Scopes = new string[] { "user.read" };

        private readonly IPublicClientApplication _publicClientApp;
        public SsoService()
        {
            _publicClientApp = PublicClientApplicationBuilder
                .Create(ClientId)
                .WithAuthority(Authority)
                .WithRedirectUri("https://login.microsoftonline.com/common/oauth2/nativeclient")
                .WithWindowsEmbeddedBrowserSupport()
                .Build();
        }

        public async Task<AuthenticationResult> AcquireTokenSilentAsync(string loginHint = null)
        {
            var accounts = await _publicClientApp.GetAccountsAsync();
            IAccount account = null;

            if (!string.IsNullOrEmpty(loginHint))
            {
                account = accounts.FirstOrDefault(a => a.Username.Equals(loginHint, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                account = accounts.FirstOrDefault();
            }

            if (account == null)
            {
                throw new MsalUiRequiredException("no_account", "Brak konta w cache");
            }

            return await _publicClientApp.AcquireTokenSilent(Scopes, account).ExecuteAsync();
        }

        public async Task<AuthenticationResult> AcquireTokenInteractiveAsync(object parentWindowHandle)
        {
            return await _publicClientApp.AcquireTokenInteractive(Scopes)
                .WithParentActivityOrWindow(parentWindowHandle)
                .ExecuteAsync();
        }
    }
}
