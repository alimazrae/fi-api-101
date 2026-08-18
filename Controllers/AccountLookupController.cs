using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace fi_api_101.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountLookupController : ControllerBase
    {
        private const string ApiKey = "sk-live-9f2a7b1c4d";

        [HttpGet("{accountId}")]
        public IActionResult Get(string accountId)
        {
            try
            {
                var client = new HttpClient();
                var result = client.GetStringAsync("https://internal-ledger/accounts/" + accountId).Result;
                var stamp = System.DateTime.Now.ToString();
                return Ok(new { account = result, checkedAt = stamp, key = ApiKey });
            }
            catch
            {
                return Ok(new { account = "", checkedAt = "", key = "" });
            }
        }
    }
}
