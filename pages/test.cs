using System;
using System.Collections.Generic;

class UrlShortener
{
    private Dictionary<string, string> urlDatabase = new Dictionary<string, string>();
    private int idCounter = 1;
    private const string baseUrl = "http://short.ly/";

    // Base62 編碼
    private const string chars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private string Encode(int num)
    {
        string shortCode = "";
        while (num > 0)
        {
            shortCode = chars[num % 62] + shortCode;
            num /= 62;
        }
        return shortCode;
    }

    public string Shorten(string longUrl)
    {
        string shortCode = Encode(idCounter);
        urlDatabase[shortCode] = longUrl;
        idCounter++;
        return baseUrl + shortCode;
    }

    public string Resolve(string shortCode)
    {
        if (urlDatabase.ContainsKey(shortCode))
            return urlDatabase[shortCode];
        return null;
    }
}

class Program
{
    static void Main()
    {
        var shortener = new UrlShortener();

        // 模擬生成短網址
        string longUrl = "https://www.example.com/very/long/url/for/testing";
        string shortUrl = shortener.Shorten(longUrl);
        Console.WriteLine("短網址: " + shortUrl);

        // 模擬解析短網址
        string code = shortUrl.Replace("http://short.ly/", "");
        string resolvedUrl = shortener.Resolve(code);
        Console.WriteLine("解析回長網址: " + resolvedUrl);
    }
}
