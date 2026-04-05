namespace Course_work // простір імен (об'єднує всі файли проєкту)
{
    internal static class Program // головний клас запуску програми
    {
        [STAThread] // атрибут: вказує, що програма працює в однопоточному режимі (потрібно для WinForms)
        static void Main() // головна точка входу в програму (звідси все починається)
        {
            ApplicationConfiguration.Initialize();
            // ініціалізація налаштувань програми (шрифти, DPI, візуальні стилі Windows)

            Application.Run(new Form1());
            // запуск головної форми Form1 (саме тут відкривається вікно програми)
        }
    }
}