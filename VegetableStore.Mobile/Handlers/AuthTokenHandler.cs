
//Attaches JWT to outgoing requests
using System.Net.Http.Headers;
using VegetableStore.Mobile.Pages;

namespace VegetableStore.Mobile.Handlers;

public class AuthTokenHandler : DelegatingHandler
{
    private static bool _isRedirecting;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = await SecureStorage.Default.GetAsync("auth_token");

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            if (!_isRedirecting)
            {
                _isRedirecting = true;

                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    try
                    {
                        SecureStorage.Default.Remove("auth_token");
                        SecureStorage.Default.Remove("customer_id");
                        SecureStorage.Default.Remove("full_name");
                        SecureStorage.Default.Remove("email");
                        SecureStorage.Default.Remove("roles");

                        if (Shell.Current != null)
                        {
                            await Shell.Current.GoToAsync(
                                nameof(LoginPage));

                            await Shell.Current.DisplayAlertAsync(
                                "Session Expired",
                                "Your session has expired. Please log in again.",
                                "OK");
                        }
                    }
                    finally
                    {
                        _isRedirecting = false;
                    }
                });
            }
        }

        return response;
    }
}