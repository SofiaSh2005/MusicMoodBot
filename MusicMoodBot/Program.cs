using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot; //основная библиотека для работы с Telegram API
using Telegram.Bot.Polling; //отвечает за получение сообщений от пользователей
using Telegram.Bot.Types; //содержит типы данных, которые используются Telegram
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups; //используется для создания кнопок

class Program
{

    static readonly ITelegramBotClient bot = new TelegramBotClient("8053975179:AAFQ9grMeblrhhHbk088WiaWOPW3oxQr9jc"); //создаёт объект бота и подключается к Telegram с помощью токена

    const string BTN_MAIN_SELECT_MOOD = "Выбрать настроение"; //подписи для кнопок в меню
    const string BTN_MAIN_SELECT_GENRE = "Выбрать жанр";
    const string BTN_BACK_MAIN = "Вернуться в главное меню";

    // ЖАНРЫ
    static readonly Dictionary<string, List<(string Title, string Url)>> tracksByGenre = new() //ключ (жанр) → значение (список Название + ссылка)
    {
        ["Поп"] = new() //в словарь tracksByGenre по ключу ПОП запиши список песен
        {
            ("Zivert — WAKE UP!", "https://music.yandex.ru/track/105385636?utm_source=desktop&utm_medium=copy_link"),
            ("Легенды ПРО - Руки вверх", "https://music.yandex.ru/track/38436687?utm_source=desktop&utm_medium=copy_link"),
            ("СЕРЕБРО — Мало тебя", "https://music.yandex.ru/track/50638305?utm_source=desktop&utm_medium=copy_link"),
            ("Dabro — Юность", "https://music.yandex.ru/track/65851540?utm_source=desktop&utm_medium=copy_link"),
            ("JONY — Титры", "https://music.yandex.ru/track/104096833?utm_source=desktop&utm_medium=copy_link")
        },
        ["Джаз"] = new()
        {
            ("Miles Davis — So What", "https://music.yandex.ru/track/63508064?utm_source=desktop&utm_medium=copy_link"),
            ("Louis Armstrong — What a Wonderful World", "https://music.yandex.ru/track/10892?utm_source=desktop&utm_medium=copy_link"),
            ("Nina Simone — Feeling Good", "https://music.yandex.ru/track/24610?utm_source=desktop&utm_medium=copy_link"),
            ("Frank Sinatra — Fly Me to the Moon", "https://music.yandex.ru/track/152494?utm_source=desktop&utm_medium=copy_link"),
            ("Chet Baker — My Funny Valentine", "https://music.yandex.ru/track/250607?utm_source=desktop&utm_medium=copy_link")
        },
        ["Классическая музыка"] = new()
        {
            ("Бетховен — Лунная соната", "https://music.yandex.ru/track/3464879?utm_source=desktop&utm_medium=copy_link"),
            ("Моцарт — Маленькая ночная серенада", "https://music.yandex.ru/track/138627303?utm_source=desktop&utm_medium=copy_link"),
            ("Бах — Токката и фуга", "https://music.yandex.ru/track/38557126?utm_source=desktop&utm_medium=copy_link"),
            ("Вивальди — Времена года", "https://music.yandex.ru/album/5250459?utm_source=desktop&utm_medium=copy_link"),
            ("Чайковский — Лебединое озеро", "https://music.yandex.ru/album/26814612?utm_source=desktop&utm_medium=copy_link")
        },
        ["Рок"] = new()
        {
            ("Кино — Группа крови", "https://music.yandex.ru/track/38633712?utm_source=desktop&utm_medium=copy_link"),
            ("Сплин — Выхода нет", "https://music.yandex.ru/track/39089632?utm_source=desktop&utm_medium=copy_link"),
            ("Звери — Районы-кварталы", "https://music.yandex.ru/track/17563784?utm_source=desktop&utm_medium=copy_link"),
            ("Би-2 — Мой рок-н-ролл", "https://music.yandex.ru/track/580880?utm_source=desktop&utm_medium=copy_link"),
            ("Король и Шут — Кукла колдуна", "https://music.yandex.ru/track/50685843?utm_source=desktop&utm_medium=copy_link")
        },
        ["Попса"] = new()
        {
            ("Филипп Киркоров — Цвет настроения синий", "https://music.yandex.ru/track/39796791?utm_source=desktop&utm_medium=copy_link"),
            ("SHAMAN — Я русский", "https://music.yandex.ru/track/105927832?utm_source=desktop&utm_medium=copy_link"),
            ("Дима Билан — Держи", "https://music.yandex.ru/track/35631321?utm_source=desktop&utm_medium=copy_link"),
            ("Максим — Знаешь ли ты", "https://music.yandex.ru/track/144436370?utm_source=desktop&utm_medium=copy_link"),
            ("Валерия — Часики", "https://music.yandex.ru/track/24344290?utm_source=desktop&utm_medium=copy_link")
        }
    };

    // НАСТРОЕНИЕ
    static readonly Dictionary<string, List<(string Title, string Url)>> tracksByMood = new() //ключ (настроение) + значение (название+ссылка)
    {
        ["Грустное"] = new()
        {
            ("Баста — Sansara", "https://music.yandex.ru/track/48591706?utm_source=desktop&utm_medium=copy_link"),
            ("Oxxxymiron — Где нас нет", "https://music.yandex.ru/track/34942409?utm_source=desktop&utm_medium=copy_link"),
            ("ЛСП — Не нужна", "https://music.yandex.ru/track/25427161?utm_source=desktop&utm_medium=copy_link"),
            ("Скриптонит — Положение", "https://music.yandex.ru/track/48592141?utm_source=desktop&utm_medium=copy_link"),
            ("ooes — Права", "https://music.yandex.ru/track/84844007?utm_source=desktop&utm_medium=copy_link")
        },
        ["Весёлое"] = new()
        {
            ("MC DOP — На стиле", "https://music.yandex.ru/track/101887633?utm_source=desktop&utm_medium=copy_link"),
            ("Little Big — Uno", "https://music.yandex.ru/track/63591534?utm_source=desktop&utm_medium=copy_link"),
            ("Zivert — Life", "https://music.yandex.ru/track/45499814?utm_source=desktop&utm_medium=copy_link"),
            ("Артур Пирожков — Алкоголичка", "https://music.yandex.ru/track/54833725?utm_source=desktop&utm_medium=copy_link"),
            ("Artik & Asti — Под гипнозом", "https://music.yandex.ru/track/51452575?utm_source=desktop&utm_medium=copy_link")
        },
        ["Энергичное"] = new()
        {
            ("Miyagi & Эндшпиль — Freeman", "https://music.yandex.ru/track/48542855?utm_source=desktop&utm_medium=copy_link"),
            ("The Hatters — Танцы", "https://music.yandex.ru/track/54011471?utm_source=desktop&utm_medium=copy_link"),
            ("T-Fest — Улети", "https://music.yandex.ru/track/48591724?utm_source=desktop&utm_medium=copy_link"),
            ("Face — Юморист", "https://music.yandex.ru/track/135725215?utm_source=desktop&utm_medium=copy_link"),
            ("Timati — Баклажан", "https://music.yandex.ru/track/28949493?utm_source=desktop&utm_medium=copy_link")
        },
        ["Спокойное"] = new()
        {
            ("Marconi Union — Weightless", "https://music.yandex.ru/track/5567294?utm_source=desktop&utm_medium=copy_link"),
            ("Clair de Lune — Debussy", "https://music.yandex.ru/track/4202035?utm_source=desktop&utm_medium=copy_link"),
            ("ELMAN — С неба", "https://music.yandex.ru/track/138504764?utm_source=desktop&utm_medium=copy_link"),
            ("Zivert — Гудбай", "https://music.yandex.ru/track/140656672?utm_source=desktop&utm_medium=copy_link"),
            ("Ay Yola — Homay", "https://music.yandex.ru/track/136848644?utm_source=desktop&utm_medium=copy_link")
        }
    };

    static async Task Main()
    {
        using var cts = new CancellationTokenSource();
        var receiverOptions = new ReceiverOptions //настройки для приёма апдейтов
        {
            AllowedUpdates = Array.Empty<UpdateType>() //разрешить все типы обновлений (соо, нажатия и тд)
        };

        bot.StartReceiving(UpdateHandler, ErrorHandler, receiverOptions, cts.Token); //бот начинает получать обновления (метод апдейт, ошибки, прием, токен отмены)

        var me = await bot.GetMeAsync(); //запрос информации о боте у тг
        Console.WriteLine($"Бот @{me.Username} запущен! Нажми Enter для остановки.");
        Console.ReadLine(); //метод блокирует выполнение пока пользователь не нажал энтер  
        cts.Cancel(); //отмена обновлений
    }

    static async Task UpdateHandler(ITelegramBotClient botClient, Update update, CancellationToken token) //когда совершилось действие
        //обьект бота для отправки соо - информация о событии - остановка
    {
        if (update.Message is not { } msg || msg.Text is null)
            return;

        var chatId = msg.Chat.Id; //уникальный идентификатор
        var text = msg.Text.Trim(); //текст соо пользователя.удаляем пробелы

        switch (text) //проверяем введеный текст
        {
            case "/start":
                await ShowMainMenu(chatId); //показать меню
                return;

            case BTN_MAIN_SELECT_GENRE:
                await ShowGenreMenu(chatId);
                return;

            case BTN_MAIN_SELECT_MOOD:
                await ShowMoodMenu(chatId);
                return;

            case BTN_BACK_MAIN:
                await ShowMainMenu(chatId);
                return;
        }

        // Проверка жанра
        if (tracksByGenre.ContainsKey(text)) //если ли в словаре этот ключ
        {
            await ShowAllTracks(chatId, "Жанр", text, tracksByGenre[text]); //вызываем - передаем тип - имя - список
            return;
        }

        // Проверка настроения
        if (tracksByMood.ContainsKey(text))
        {
            await ShowAllTracks(chatId, "Настроение", text, tracksByMood[text]);
            return;
        }

        await bot.SendTextMessageAsync(chatId, "❓ Не понял команду, попробуй выбрать из меню.");
    }

    static async Task ShowMainMenu(long chatId) //меню
    {
        var keyboard = new ReplyKeyboardMarkup(new[] //обьект клавиатура - класс для создания клавы
        {
            new KeyboardButton[] { BTN_MAIN_SELECT_MOOD, BTN_MAIN_SELECT_GENRE }
        })
        { ResizeKeyboard = true }; 

        await bot.SendTextMessageAsync(chatId, "🎵 Привет! Выбери настроение или жанр", replyMarkup: keyboard); //прикрепляем клаву к соо
    }

    static async Task ShowGenreMenu(long chatId) //жанр
    {
        var buttons = new List<KeyboardButton[]>(); //список кнопок
        foreach (var genre in tracksByGenre.Keys)
            buttons.Add(new[] { new KeyboardButton(genre) });

        buttons.Add(new[] { new KeyboardButton(BTN_BACK_MAIN) });

        var markup = new ReplyKeyboardMarkup(buttons.ToArray()) { ResizeKeyboard = true }; //клавиатура с жанрами
        await bot.SendTextMessageAsync(chatId, "🎧 Выбери жанр:", replyMarkup: markup); //под сообщением показать кнопки
    }

    static async Task ShowMoodMenu(long chatId) //настрbrgbfg
    {
        var buttons = new List<KeyboardButton[]>();//список кнопок
        foreach (var mood in tracksByMood.Keys)
            buttons.Add(new[] { new KeyboardButton(mood) });

        buttons.Add(new[] { new KeyboardButton(BTN_BACK_MAIN) });

        var markup = new ReplyKeyboardMarkup(buttons.ToArray()) { ResizeKeyboard = true }; //клавиатура с настроениями
        await bot.SendTextMessageAsync(chatId, "🎭 Выбери настроение:", replyMarkup: markup); //под сообщением показать кнопки
    }

    static async Task ShowAllTracks(long chatId, string type, string name, List<(string Title, string Url)> tracks) //ID- жанр или настр - название ж или н - список трек + ссылка
    {
        string text = $"*{type}:* {name}\n\n"; // $ можно вставлять значения перемнных сразу в {}   * * жирный текст
        foreach (var (title, url) in tracks)
            text += $"• [{EscapeMarkdown(title)}]({url})\n";

        var markup = new ReplyKeyboardMarkup(new[] //новый обьект клавиатуры
        {
            new KeyboardButton[] { BTN_BACK_MAIN }
        })
        { ResizeKeyboard = true };

        await bot.SendTextMessageAsync(chatId, text, parseMode: ParseMode.Markdown, replyMarkup: markup); //типо жирный и точки
    }

    static string EscapeMarkdown(string s) //Функция заменяет символы на экранированные, добав. перед ними \
    {
        return s.Replace("[", "\\[").Replace("]", "\\]").Replace("(", "\\(").Replace(")", "\\)");
    }

    static Task ErrorHandler(ITelegramBotClient botClient, Exception ex, CancellationToken token)
    {
        Console.WriteLine($"❗ Ошибка: {ex.Message}"); //ex хранит ошибку и передает ее в консоль
        return Task.CompletedTask;
    }
}
