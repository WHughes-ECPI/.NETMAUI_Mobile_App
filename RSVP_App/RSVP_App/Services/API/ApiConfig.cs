using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RSVP_App.Services.API;

public static class ApiConfig
{
    private const string Port = "54336";

    public static string BaseUrl
    {
        get
        {
            return $"http://localhost:{Port}/";
        }
    }
}
