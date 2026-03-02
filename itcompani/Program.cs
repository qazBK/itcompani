namespace itcompani
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool exitprogram = false;


            while (!exitprogram)
            {
                using (var formLogin = new FormLogin())
                {
                    if (formLogin.ShowDialog() == DialogResult.OK)
                    {
                        using (var formMenu = new FormTasc(formLogin.CurentUser, formLogin.IsGauste))
                        {

                            if (formMenu.ShowDialog() == DialogResult.OK)
                            {
                                continue;

                            }
                        }
                    }
                    else
                    {
                        exitprogram = true;
                    }
                }
            }
        }
    }
}