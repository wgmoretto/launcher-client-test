using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

internal static class Demo
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "demo-started.txt"), DateTime.UtcNow.ToString("O") + Environment.NewLine + Environment.CurrentDirectory);
        var window = new Form { Text = "Main.exe - Client de demonstracao", ClientSize = new Size(520, 190), StartPosition = FormStartPosition.CenterScreen };
        window.Controls.Add(new Label {
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12),
            Text = "Main.exe iniciado pelo launcher.\n\nClient ficticio para testar atualizacoes.\nFeche esta janela antes de atualizar."
        });
        Application.Run(window);
    }
}
