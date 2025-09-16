namespace IdazmahairakoInterfazea
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }

    public class Esaldia
    {
        //Atributuak
        public string esaldiaBatuta;
        private string Hitza { get; set; }

        public string EsaldiaBatuta 
        { 
            get { return esaldiaBatuta; } 
        }

        public void SetEsaldiaBatuta(string hitza)
        {
            esaldiaBatuta = esaldiaBatuta + " " + hitza;
        }
    }
}