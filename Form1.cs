using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System.Media;

namespace CITA_PREVIA_EXTRANJERÍA
{
    public partial class Form1 : Form
    {
        private const string AppointmentUrl = "https://icp.administracionelectronica.gob.es/icpplus/index.html";
        private IWebDriver? driver;
        private bool siteReady;
        private bool provinceSelected;
        private bool procedureStepReady;
        private bool procedureSelected;
        private bool accessStepReady;
        private bool claveButtonClicked;

        public Form1()
        {
            InitializeComponent();
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            FormClosed += Form1_FormClosed;
            AppendStatus("Сайт записи откроется в отдельном окне Firefox. Обычный Firefox и его профиль останутся без изменений.");
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            SetBusy(true);
            try
            {
                if (driver is null)
                {
                    AppendStatus("Запускается Firefox...");
                    driver = await Task.Run(() =>
                    {
                        var options = new FirefoxOptions { PageLoadStrategy = PageLoadStrategy.Eager };
                        options.SetPreference("security.enterprise_roots.enabled", true);
                        options.UnhandledPromptBehavior = UnhandledPromptBehavior.Ignore;
                        var firefoxDriver = new FirefoxDriver(options);
                        firefoxDriver.Manage().Window.Maximize();
                        firefoxDriver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(40);
                        return (IWebDriver)firefoxDriver;
                    });
                }

                var currentDriver = driver!;
                AppendStatus("Открывается сайт записи...");
                var navigationError = await Task.Run(() => NavigateWithRetry(currentDriver));
                if (navigationError is not null)
                {
                    siteReady = false;
                    if (navigationError is InsecureCertificateException)
                    {
                        AppendStatus("Firefox отклонил TLS-сертификат сайта. Проверьте дату и время Windows, VPN/прокси и HTTPS-проверку антивируса.");
                        var certificateDetails = GetFirefoxErrorDetails(currentDriver);
                        if (!string.IsNullOrWhiteSpace(certificateDetails))
                            AppendStatus($"Подробности Firefox: {certificateDetails}");
                        AppendStatus("Не вводите данные Cl@ve и не обходите предупреждение о сертификате. После исправления причины нажмите «Открыть окно автоматизации».");
                    }
                    else
                    {
                        AppendStatus($"Сайт не ответил после нескольких попыток: {navigationError.Message}");
                        AppendStatus("Окно Firefox оставлено открытым. Проверьте соединение и нажмите «Открыть окно автоматизации», чтобы повторить переход.");
                    }
                    return;
                }

                siteReady = true;
                provinceSelected = false;
                procedureStepReady = false;
                procedureSelected = false;
                accessStepReady = false;
                claveButtonClicked = false;
                AppendStatus("Сайт открыт. Нажмите «Выбрать Madrid».");
            }
            catch (Exception ex)
            {
                siteReady = false;
                if (ex is InsecureCertificateException)
                {
                    AppendStatus("Firefox отклонил TLS-сертификат сайта. Проверьте дату и время Windows, VPN/прокси и HTTPS-проверку антивируса.");
                    var certificateDetails = GetFirefoxErrorDetails(driver);
                    if (!string.IsNullOrWhiteSpace(certificateDetails))
                        AppendStatus($"Подробности Firefox: {certificateDetails}");
                    AppendStatus("Не вводите данные Cl@ve и не обходите предупреждение о сертификате. После исправления причины нажмите «Открыть окно автоматизации».");
                }
                else
                {
                    AppendStatus($"Сайт не ответил после нескольких попыток: {ex.Message}");
                    AppendStatus("Окно Firefox оставлено открытым. Проверьте соединение и нажмите «Открыть окно автоматизации», чтобы повторить переход.");
                }
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static WebDriverException? NavigateWithRetry(IWebDriver currentDriver)
        {
            Exception? lastError = null;
            for (var attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    currentDriver.Navigate().GoToUrl(AppointmentUrl);
                    return null;
                }
                catch (WebDriverException ex)
                {
                    if (ex is InsecureCertificateException)
                        return ex;
                    lastError = ex;
                    if (attempt < 3) Thread.Sleep(TimeSpan.FromSeconds(3));
                }
            }

            return new WebDriverException("icp.administracionelectronica.gob.es не ответил за 3 попытки. Проверьте доступность сайта или сетевое подключение.", lastError);
        }

        private static string GetFirefoxErrorDetails(IWebDriver? currentDriver)
        {
            if (currentDriver is not IJavaScriptExecutor javascriptExecutor) return string.Empty;
            try
            {
                var message = javascriptExecutor.ExecuteScript(
                    "return document.body ? document.body.innerText : ''; ") as string;
                return string.IsNullOrWhiteSpace(message)
                    ? string.Empty
                    : string.Join(" ", message.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Take(30));
            }
            catch (WebDriverException)
            {
                return string.Empty;
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (!TryGetDriver(out var currentDriver)) return;
            SetBusy(true);
            try
            {
                var provinceList = await Task.Run(() => WaitForProvinceList(currentDriver, TimeSpan.FromSeconds(60)));
                if (provinceList is null)
                {
                    AppendStatus("Форма выбора провинции не появилась за 60 секунд.");
                    AppendStatus($"Адрес: {currentDriver.Url}; заголовок: {currentDriver.Title}");
                    var pageText = GetFirefoxErrorDetails(currentDriver);
                    if (!string.IsNullOrWhiteSpace(pageText)) AppendStatus($"Текст страницы: {pageText}");
                    return;
                }

                await Task.Run(() =>
                {
                    var select = new SelectElement(provinceList);
                    var madrid = select.Options.FirstOrDefault(option =>
                        string.Equals(option.Text.Trim(), "Madrid", StringComparison.OrdinalIgnoreCase));
                    if (madrid is null)
                        throw new InvalidOperationException("В списке провинций нет пункта Madrid.");

                    var optionIndex = select.Options.IndexOf(madrid);
                    var changed = ((IJavaScriptExecutor)currentDriver).ExecuteScript(
                        "const s=arguments[0], i=arguments[1]; if(i<0 || i>=s.options.length) return false; s.selectedIndex=i; s.dispatchEvent(new Event('input',{bubbles:true})); s.dispatchEvent(new Event('change',{bubbles:true})); return s.selectedIndex===i;",
                        provinceList, optionIndex);
                    if (changed is not true)
                        throw new InvalidOperationException("Не удалось выбрать Madrid на странице.");
                });
                provinceSelected = true;
                AppendStatus("Выбрана провинция Madrid. Нажмите «Continuar».");
            }
            catch (Exception ex)
            {
                AppendStatus($"Не удалось выбрать Madrid: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            if (!TryGetDriver(out var currentDriver)) return;
            SetBusy(true);
            try
            {
                var nextStepFound = await Task.Run(() =>
                {
                    var alreadyOnNextStep = FindOfficeOrProcedureList(currentDriver) is not null;
                    if (!alreadyOnNextStep)
                        ClickPageElement(currentDriver, currentDriver.FindElement(By.CssSelector("#btnAceptar")));
                    return WaitForOfficeOrProcedureList(currentDriver, TimeSpan.FromSeconds(30)) is not null;
                });
                procedureStepReady = nextStepFound;
                if (nextStepFound)
                    AppendStatus("Следующий шаг открыт. Если сайт просит выбрать oficina, выберите её в Firefox, затем нажмите «Выбрать Toma de huellas».");
                else
                {
                    AppendStatus("После «Continuar» не найден список oficina или процедур. Проверьте страницу Firefox.");
                    AppendStatus($"Адрес: {currentDriver.Url}; заголовок: {currentDriver.Title}");
                    var pageText = GetFirefoxErrorDetails(currentDriver);
                    if (!string.IsNullOrWhiteSpace(pageText)) AppendStatus($"Текст страницы: {pageText}");
                }
            }
            catch (Exception ex)
            {
                AppendStatus($"Не удалось перейти к списку процедур: {ex.Message}");
                AppendStatus($"Адрес текущей страницы: {currentDriver.Url}");
                var pageDetails = GetFirefoxErrorDetails(currentDriver);
                if (!string.IsNullOrWhiteSpace(pageDetails))
                    AppendStatus($"Текст страницы: {pageDetails}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            if (!TryGetDriver(out var currentDriver)) return;
            SetBusy(true);
            AppendStatus("Ожидаю, пока на сайте появится процедура Toma de huellas (4010). Если потребуется, выберите oficina в окне Firefox.");
            try
            {
                await Task.Run(() =>
                {
                    var wait = new WebDriverWait(currentDriver, TimeSpan.FromSeconds(120));
                    var procedureList = wait.Until(d =>
                    {
                        foreach (var list in d.FindElements(By.CssSelector(
                                     "select[name^='tramiteGrupo'], select[id^='tramiteGrupo']")))
                        {
                            if (!list.Displayed || !list.Enabled) continue;
                            var option = new SelectElement(list).Options.FirstOrDefault(candidate =>
                                candidate.GetDomAttribute("value") == "4010" ||
                                candidate.Text.Contains("TOMA DE HUELLAS", StringComparison.OrdinalIgnoreCase));
                            if (option is not null)
                                return list;
                        }
                        return null;
                    })!;

                    var select = new SelectElement(procedureList);
                    var huellasOption = select.Options.First(option =>
                        option.GetDomAttribute("value") == "4010" ||
                        option.Text.Contains("TOMA DE HUELLAS", StringComparison.OrdinalIgnoreCase));
                    var optionIndex = select.Options.IndexOf(huellasOption);
                    var changed = ((IJavaScriptExecutor)currentDriver).ExecuteScript(
                        "const s=arguments[0], i=arguments[1]; if(i<0 || i>=s.options.length) return false; s.selectedIndex=i; s.dispatchEvent(new Event('input',{bubbles:true})); s.dispatchEvent(new Event('change',{bubbles:true})); return s.selectedIndex===i;",
                        procedureList, optionIndex);
                    if (changed is not true)
                        throw new InvalidOperationException("Не удалось установить выбранную процедуру на странице.");
                });
                procedureSelected = true;
                AppendStatus("Выбрано Toma de huellas (код 4010). Нажмите вторую кнопку «Continuar».");
            }
            catch (Exception ex)
            {
                if (ex is WebDriverTimeoutException)
                    AppendStatus("Сайт не показал Toma de huellas (4010) за 2 минуты. Проверьте, что в окне Firefox выбрана oficina, затем нажмите кнопку выбора процедуры ещё раз.");
                else
                    AppendStatus($"Не удалось выбрать Toma de huellas: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private bool TryGetDriver(out IWebDriver currentDriver)
        {
            if (driver is not null)
            {
                try
                {
                    _ = driver.WindowHandles;
                    currentDriver = driver;
                    return true;
                }
                catch (WebDriverException)
                {
                    driver = null;
                }
            }

            currentDriver = null!;
            AppendStatus("Сначала нажмите «Открыть окно автоматизации».");
            SetBusy(false);
            return false;
        }

        private void SetBusy(bool busy)
        {
            button1.Enabled = !busy;
            var browserIsOpen = driver is not null;
            button2.Enabled = !busy && browserIsOpen && siteReady;
            button3.Enabled = !busy && browserIsOpen && siteReady && provinceSelected && !procedureStepReady;
            button4.Enabled = !busy && browserIsOpen && siteReady && procedureStepReady;
            button5.Enabled = !busy && browserIsOpen && siteReady && procedureSelected;
            button6.Enabled = !busy && browserIsOpen && siteReady && accessStepReady && !claveButtonClicked;
            button7.Enabled = !busy && browserIsOpen && siteReady && claveButtonClicked;
        }

        private static IWebElement? WaitForOfficeOrProcedureList(IWebDriver currentDriver, TimeSpan timeout)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            while (stopwatch.Elapsed < timeout)
            {
                var found = FindOfficeOrProcedureList(currentDriver);
                if (found is not null) return found;
                Thread.Sleep(300);
            }
            return null;
        }

        private static IWebElement? FindOfficeOrProcedureList(IWebDriver currentDriver) =>
            currentDriver.FindElements(By.CssSelector(
                    "select[name^='tramiteGrupo'], select[id^='tramiteGrupo'], select#sede, select[name='sede'], #btnAccesoClave"))
                .FirstOrDefault(element => element.Displayed && element.Enabled);

        private static IWebElement? WaitForProvinceList(
            IWebDriver currentDriver,
            TimeSpan timeout,
            bool acceptConfirmations = false,
            Action? onConfirmationAccepted = null)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            while (stopwatch.Elapsed < timeout)
            {
                try
                {
                    var provinceList = currentDriver.FindElements(By.CssSelector("select#form, select[name='form']"))
                        .FirstOrDefault(element => element.Displayed && element.Enabled);
                    if (provinceList is not null) return provinceList;
                }
                catch (UnhandledAlertException) when (acceptConfirmations)
                {
                    if (AcceptOpenConfirmation(currentDriver)) onConfirmationAccepted?.Invoke();
                }
                Thread.Sleep(300);
            }
            return null;
        }

        private static void ClickPageElement(IWebDriver currentDriver, IWebElement element)
        {
            var javascript = (IJavaScriptExecutor)currentDriver;
            javascript.ExecuteScript("arguments[0].scrollIntoView({block:'center', inline:'center'});", element);
            try
            {
                element.Click();
            }
            catch (ElementClickInterceptedException)
            {
                try
                {
                    javascript.ExecuteScript("arguments[0].click();", element);
                }
                catch (WebDriverTimeoutException ex) when (IsNavigationTimeout(ex))
                {
                    // The click started navigation; the caller waits for the destination.
                }
            }
            catch (WebDriverTimeoutException ex) when (IsNavigationTimeout(ex))
            {
                // Firefox timed out while waiting for navigation triggered by the click.
            }
        }

        private static bool IsNavigationTimeout(WebDriverTimeoutException exception) =>
            exception.Message.Contains("Navigation timed out", StringComparison.OrdinalIgnoreCase);

        private static bool AcceptOpenConfirmation(IWebDriver currentDriver)
        {
            try
            {
                currentDriver.SwitchTo().Alert().Accept();
                return true;
            }
            catch (NoAlertPresentException)
            {
                return false;
            }
        }

        private static string GetOpenAlertText(IWebDriver currentDriver)
        {
            try { return currentDriver.SwitchTo().Alert().Text; }
            catch (WebDriverException) { return string.Empty; }
        }

        private void AppendStatus(string message) => textBox1.AppendText($"{DateTime.Now:HH:mm:ss}  {message}{Environment.NewLine}");

        private async Task CloseBrowserAsync()
        {
            var existingDriver = driver;
            driver = null;
            siteReady = false;
            if (existingDriver is not null)
            {
                await Task.Run(() =>
                {
                    try { existingDriver.Quit(); }
                    catch (WebDriverException) { }
                    finally { existingDriver.Dispose(); }
                });
            }
        }

        private async void Form1_FormClosed(object? sender, FormClosedEventArgs e) => await CloseBrowserAsync();

        private async void button5_Click(object sender, EventArgs e)
        {
            if (!TryGetDriver(out var currentDriver)) return;
            SetBusy(true);
            try
            {
                await Task.Run(() =>
                {
                    var clavePageAlreadyOpen = currentDriver.FindElements(By.Id("btnAccesoClave"))
                        .Any(element => element.Displayed && element.Enabled);
                    if (!clavePageAlreadyOpen)
                    {
                        ClickPageElement(currentDriver, currentDriver.FindElement(By.CssSelector("#btnAceptar")));
                        var wait = new WebDriverWait(currentDriver, TimeSpan.FromSeconds(120));
                        wait.Until(d => d.FindElements(By.Id("btnAccesoClave"))
                            .FirstOrDefault(element => element.Displayed && element.Enabled));
                    }
                });
                accessStepReady = true;
                AppendStatus("Открылся экран «Presentación con Cl@ve». Нажмите одноимённую кнопку в этом приложении.");
            }
            catch (Exception ex)
            {
                if (ex is UnhandledAlertException)
                {
                    var alertText = GetOpenAlertText(currentDriver);
                    AppendStatus(string.IsNullOrWhiteSpace(alertText)
                        ? "Сайт показал диалог подтверждения. Ответьте на него в Firefox, затем снова нажмите «Continuar» — программа проверит страницу и не повторит переход, если Cl@ve уже открыт."
                        : $"Сайт показал диалог: «{alertText}». Ответьте на него в Firefox, затем снова нажмите «Continuar».");
                }
                else
                    AppendStatus($"Не удалось открыть экран Cl@ve: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void button6_Click(object sender, EventArgs e)
        {
            if (!TryGetDriver(out var currentDriver)) return;
            SetBusy(true);
            try
            {
                await Task.Run(() =>
                {
                    var wait = new WebDriverWait(currentDriver, TimeSpan.FromSeconds(15));
                    var accesoClave = wait.Until(d => d.FindElements(By.Id("btnAccesoClave"))
                        .FirstOrDefault(element => element.Displayed && element.Enabled));
                    ClickPageElement(currentDriver, accesoClave!);
                });
                claveButtonClicked = true;
                AppendStatus("Нажат блок «Presentación con Cl@ve». Завершите действия на сайте; после отправки формы нажмите «Проверить результат».");
            }
            catch (Exception ex)
            {
                AppendStatus($"Не удалось нажать «Presentación con Cl@ve»: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void button7_Click(object sender, EventArgs e)
        {
            if (!TryGetDriver(out var currentDriver)) return;
            SetBusy(true);
            try
            {
                var returnResult = await Task.Run(() =>
                {
                    var warning = currentDriver.FindElements(By.Id("warning"))
                        .FirstOrDefault(element => element.Displayed &&
                            element.Text.Contains("En este momento no hay citas disponibles", StringComparison.OrdinalIgnoreCase));
                    if (warning is null) return (Returned: false, ConfirmationAccepted: false);

                    var volverButton = currentDriver.FindElements(By.Id("btnVolver"))
                        .FirstOrDefault(element => element.Displayed && element.Enabled);
                    if (volverButton is null) return (Returned: false, ConfirmationAccepted: false);

                    try
                    {
                        ClickPageElement(currentDriver, volverButton);
                    }
                    catch (UnhandledAlertException)
                    {
                        // The Volver click opened the site's confirmation dialog.
                    }
                    var confirmationAccepted = AcceptOpenConfirmation(currentDriver);
                    WaitForProvinceList(
                        currentDriver,
                        TimeSpan.FromSeconds(60),
                        acceptConfirmations: true,
                        onConfirmationAccepted: () => confirmationAccepted = true);
                    return (Returned: true, ConfirmationAccepted: confirmationAccepted);
                });

                if (returnResult.Returned)
                {
                    provinceSelected = false;
                    procedureStepReady = false;
                    procedureSelected = false;
                    accessStepReady = false;
                    claveButtonClicked = false;
                    var confirmationNote = returnResult.ConfirmationAccepted ? " Подтверждение возврата принято." : string.Empty;
                    AppendStatus($"Нажата кнопка «Volver», сайт вернулся к выбору провинции.{confirmationNote} Выберите Madrid и повторите шаги; затем снова станет доступна кнопка Cl@ve.");
                }
                else
                {
                    await Task.Run(PlayAvailabilityMelody);
                    AppendStatus("Сообщение об отсутствии записей не найдено. Проиграна мелодия; кнопка «Volver» не нажималась.");
                }
            }
            catch (Exception ex)
            {
                AppendStatus($"Не удалось проверить результат: {ex.Message}");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static void PlayAvailabilityMelody()
        {
            const int sampleRate = 44100;
            var notes = new (int Frequency, int DurationMs)[] { (784, 180), (988, 180), (1175, 360) };
            var samples = new List<short>();

            foreach (var (frequency, durationMs) in notes)
            {
                var noteSamples = sampleRate * durationMs / 1000;
                for (var i = 0; i < noteSamples; i++)
                {
                    var fade = Math.Min(1.0, Math.Min(i / 300.0, (noteSamples - i) / 300.0));
                    var wave = Math.Sin(2.0 * Math.PI * frequency * i / sampleRate);
                    samples.Add((short)(wave * fade * short.MaxValue * 0.35));
                }
                samples.AddRange(new short[sampleRate / 20]);
            }

            using var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream, System.Text.Encoding.ASCII, leaveOpen: true))
            {
                var dataSize = samples.Count * sizeof(short);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + dataSize);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(sampleRate);
                writer.Write(sampleRate * sizeof(short));
                writer.Write((short)sizeof(short));
                writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                writer.Write(dataSize);
                foreach (var sample in samples) writer.Write(sample);
            }

            stream.Position = 0;
            using var player = new SoundPlayer(stream);
            player.PlaySync();
        }
    }
}
