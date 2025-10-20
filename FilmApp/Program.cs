using Newtonsoft.Json;
using RestSharp;
using System.Drawing;
using System.Net;
using System.Net.Mail;

class Movie
{
    [JsonProperty("Title")]
    public string? Title { get; set; }

    [JsonProperty("Year")]
    public string? Year { get; set; }

    [JsonProperty("Genre")]
    public string? Genre { get; set; }

    [JsonProperty("Director")]
    public string? Director { get; set; }

    [JsonProperty("Actors")]
    public string? Actors { get; set; }

    [JsonProperty("Plot")]
    public string? Plot { get; set; }

    [JsonProperty("imdbRating")]
    public string? Rating { get; set; }

    [JsonProperty("Response")]
    public string? Response { get; set; }

    public string GetContent()
    {
        return
            $"Название: {Title}\n" +
            $"Год: {Year}\n" +
            $"Жанр: {Genre}\n" +
            $"Режиссёр: {Director}\n" +
            $"Рейтинг IMDb: {Rating}\n" +
            $"Актёры: {Actors}\n" +
            $"Описание: {Plot}";
    }
}

class MovieApi
{
    private readonly RestClient client;
    private readonly string apiKey;

    public MovieApi(string baseUrl, string apiKey)
    {
        client = new RestClient(baseUrl);
        client.AddDefaultHeader("User-Agent", "MyMovieApp");
        this.apiKey = apiKey;
    }

    public async Task<Movie?> GetMovieAsync(string title)
    {
        var request = new RestRequest($"?t={Uri.EscapeDataString(title)}&apikey={apiKey}", Method.Get);
        var response = await client.ExecuteAsync<Movie>(request);

        if (response.IsSuccessful && response.Data?.Response == "True")
            return response.Data;

        return null;
    }
}
class MoviePrinter
{
    public static void PrintMovie(Movie movie)
    {
        Console.WriteLine(movie.GetContent());
    }
}

class Program
{
    public static void SendMail(Movie movie)
    {
        try
        {
            var senderEmail = "sender123@gmail.com"; 
            Console.WriteLine("Enter password:");
            var senderPassword = Console.ReadLine(); 
            var receiverEmail = "receiver123@gmail.com";

            var mail = new MailMessage();
            mail.From = new MailAddress(senderEmail);
            mail.To.Add(receiverEmail);
            mail.Subject = "Тестовий лист";
            mail.Body = @"
                <html>
                <head>
                    <style>
                        body { font-family: 'Segoe UI', Arial, sans-serif; color: #333; background-color: #f5f5f5; padding: 20px; }
                        .container { max-width: 600px; margin: 0 auto; background-color: #fff; border-radius: 15px; box-shadow: 0 4px 8px rgba(0,0,0,0.1); padding: 20px; }
                        h2 { color: #1a73e8; font-size: 28px; margin-bottom: 10px; }
                        p { font-size: 16px; line-height: 1.5; }
                        .highlight { background-color: #e8f0fe; padding: 15px; border-left: 4px solid #1a73e8; border-radius: 5px; }
                        .image-container { text-align: center; margin: 20px 0; }
                        img { max-width: 100%; height: auto; border-radius: 10px; border: 2px solid #ddd; }
                        .footer { font-size: 12px; color: #888; text-align: center; margin-top: 20px; }
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <h2>{movie.Title} ({movie.Year})</h2>
                        <img src='{movie.Poster}' alt='Poster not found'>
                        <p><b>🎭 Жанр:</b> {movie.Genre}</p>
                        <p><b>🎬 Режиссёр:</b> {movie.Director}</p>
                        <p><b>👥 Актёры:</b> {movie.Actors}</p>
                        <p><b>⭐ Рейтинг IMDb:</b> {movie.Rating}</p>
                        <p><b>📜 Описание:</b> {movie.Plot}</p>
                        </div>
                        <div class='footer'>
                            Відправлено: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + @"
                        </div>
                    </div>
                </body>
                </html>";
            mail.IsBodyHtml = true; 

            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(senderEmail, senderPassword),
                EnableSsl = true
            };

            smtpClient.Send(mail);
            Console.WriteLine("Лист успішно відправлено!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введите название фильма: ");
        string title = Console.ReadLine();

        string apiKey = "1q4s42d5";

        var movieApi = new MovieApi("https://www.omdbapi.com/", apiKey);
        var movie = await movieApi.GetMovieAsync(title);

        if (movie != null)
        {
            MoviePrinter.PrintMovie(movie);

            Console.Write("\nОтправить информацию о фильме на почту? (y/n): ");
            string answer = Console.ReadLine();

            if (answer == "y")
            {
                SendMail(movie);
            }
        }
        else
        {
            Console.WriteLine("Фильм не найден или произошла ошибка!");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
