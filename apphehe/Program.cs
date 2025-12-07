using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using apphehe.GUI.frmMain;
using DevExpress.Skins;
using DevExpress.UserSkins;

namespace apphehe
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            /**/
            while (true)
            {
                using (Login lg = new Login())
                {
                    DialogResult result = lg.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        using (frmMain mf = new frmMain())
                        {
                            if (mf.ShowDialog() == DialogResult.Cancel)
                            {
                                continue;
                            }
                        }
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        break;
                    }
                }

            }
            //  Application.Run(new frmXemLichDat());
        }
    }
}