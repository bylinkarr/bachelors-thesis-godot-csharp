using System;
using System.Collections.Generic;

public static class ApiRoutes
{
    public static string Build(string baseUrl, string endpoint, params string[] parameters)
    {
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri uri) || (uri.Scheme != "http" && uri.Scheme != "https"))
            throw new ArgumentException("Adresa API musí začínať http:// alebo https://.");
        List<string> query = new List<string>();
        for (int i = 0; i < parameters.Length; i += 2)
            query.Add(Uri.EscapeDataString(parameters[i]) + "=" + Uri.EscapeDataString(parameters[i + 1] ?? ""));
        return baseUrl.TrimEnd('/') + "/" + endpoint + (query.Count > 0 ? "?" + string.Join("&", query) : "");
    }
}
