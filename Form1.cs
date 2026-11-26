using Microsoft.Playwright;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CITA_PREVIA_EXTRANJERÍA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static IPage page;

        private async void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            textBox1.Clear();

            try
            {
                // Опционально: автоматическая установка Chromium, если не ставили через PowerShell
                // Microsoft.Playwright.Program.Main(new[] { "install", "chromium" });

                // 1. Инициализация Playwright
                using var playwright = await Playwright.CreateAsync();

                // 2. Запуск браузера (Headless = false покажет окно браузера, true — скроет в фон)
                await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = false,
                    SlowMo = 50 // Небольшая задержка между действиями (в мс) для наглядности
                });

                // 3. Создание новой вкладки
                page = await browser.NewPageAsync();

                // 4. Переход на страницу
                await page.GotoAsync("https://icp.administracionelectronica.gob.es/icpplus/index.html");

                // 5. Работа с DOM: поиск поля ввода по селектору, заполнение и нажатие Enter
                //var searchInput = page.Locator("input[name='search']");
                //await searchInput.FillAsync("C Sharp");
                //await searchInput.PressAsync("Enter");

                // 6. Ожидание появления заголовка статьи и чтение текста
                //var heading = page.Locator("#firstHeading");
                //string titleText = await heading.InnerTextAsync();
                //textBox1.AppendText($"Заголовок статьи: {titleText}{Environment.NewLine}{Environment.NewLine}");

                // 7. Поиск списка элементов (например, всех подзаголовков <h2> на странице)
                //var subHeadings = page.Locator("h2");
                //int count = await subHeadings.CountAsync();

                //textBox1.AppendText($"Найдено разделов: {count}{Environment.NewLine}");
                //for (int i = 0; i < count; i++)
                //{
                //    string sectionName = await subHeadings.Nth(i).InnerTextAsync();
                //    textBox1.AppendText($"- {sectionName}{Environment.NewLine}");
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
            finally
            {
                button1.Enabled = true;
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            

            try
            {

                await page.Locator("select#form").SelectOptionAsync(new SelectOptionValue { Label = "Madrid" });

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
            finally
            {
                button2.Enabled = true;
            }


        }

        private async void button3_Click(object sender, EventArgs e)
        {
            button3.Enabled = false;


            try
            {
                await page.Locator("#btnAceptar").ClickAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
            finally
            {
                button3.Enabled = true;
            }
        }
    }
}
