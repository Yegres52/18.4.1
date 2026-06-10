using System;
using System.IO;
using System.Threading.Tasks;
using YoutubeExplode;
using YoutubeExplode.Converter;

namespace YoutubeCommandApp
{
    interface ICommand
    {
        Task ExecuteAsync();
    }

    class GetInfoCommand : ICommand
    {
        private string _videoUrl;

        public GetInfoCommand(string videoUrl)
        {
            _videoUrl = videoUrl;
        }

        public async Task ExecuteAsync()
        {
            var youtube = new YoutubeClient();

            var video = await youtube.Videos.GetAsync(_videoUrl);

            Console.WriteLine("Название видео:");
            Console.WriteLine(video.Title);

            Console.WriteLine();

            Console.WriteLine("Описание видео:");
            Console.WriteLine(video.Description);
        }
    }

    class DownloadCommand : ICommand
    {
        private string _videoUrl;

        public DownloadCommand(string videoUrl)
        {
            _videoUrl = videoUrl;
        }

        public async Task ExecuteAsync()
        {
            var youtube = new YoutubeClient();

            string outputPath = Path.Combine(AppContext.BaseDirectory, "video.mp4");

            await youtube.Videos.DownloadAsync(
                _videoUrl,
                outputPath,
                builder => builder.SetPreset(ConversionPreset.UltraFast)
            );

            Console.WriteLine("Видео скачано.");
            Console.WriteLine("Путь к файлу:");
            Console.WriteLine(outputPath);
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Введите ссылку на YouTube-видео:");
            string videoUrl = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(videoUrl))
            {
                Console.WriteLine("Ссылка не введена.");
                return;
            }

            Console.WriteLine("Выберите команду:");
            Console.WriteLine("1 - Получить информацию о видео");
            Console.WriteLine("2 - Скачать видео");

            string choice = Console.ReadLine();

            ICommand command = null;

            if (choice == "1")
            {
                command = new GetInfoCommand(videoUrl);
            }
            else if (choice == "2")
            {
                command = new DownloadCommand(videoUrl);
            }
            else
            {
                Console.WriteLine("Неизвестная команда.");
                return;
            }

            try
            {
                await command.ExecuteAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}