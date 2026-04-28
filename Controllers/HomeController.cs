using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using test.Models;

public class HomeController : Controller
{
    private readonly HttpClient _httpClient;

    public HomeController()
    {
        _httpClient = new HttpClient();
    }

    public async Task<IActionResult> Index()
    {
        string url = "https://ddragon.leagueoflegends.com/cdn/14.3.1/data/en_US/champion.json";
        var response = await _httpClient.GetStringAsync(url);
        var champions = JsonConvert.DeserializeObject<ChampionResponse>(response);
        var allChampions = champions.Data.Values.ToList();

        return View(allChampions);
    }

    public async Task<IActionResult> Stats()
    {
        string url = "https://ddragon.leagueoflegends.com/cdn/14.3.1/data/en_US/champion.json";
        var response = await _httpClient.GetStringAsync(url);
        var champions = JsonConvert.DeserializeObject<ChampionResponse>(response);

        return View(champions.Data.Values.ToList());
    }


}


