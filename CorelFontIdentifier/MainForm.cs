using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DisenGraf.CorelFontIdentifier;

public sealed class MainForm : Form
{
    private readonly CorelFontService service = new();
    private readonly TextBox output = new();
    private readonly Label status = new();

    public MainForm()
    {
        Text = "Dise�Graf+ � Identificador de letras para CorelDRAW";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(720, 450);
        Width = 900;
        Height = 600;

        var identify = new Button
        {
            Text = "Identificar selecci�n",
            AutoSize = true,
            Padding = new Padding(12, 6, 12, 6)
        };
        identify.Click += (_, _) => Identify();

        var copy = new Button
        {
            Text = "Copiar resultado",
            AutoSize = true,
            Padding = new Padding(12, 6, 12, 6)
        };
        copy.Click += (_, _) => Clipboard.SetText(output.Text);

        status.Text = "Selecciona un texto en CorelDRAW y pulsa el bot�n.";
        status.AutoSize = true;
        status.Padding = new Padding(12, 10, 12, 8);

        output.Multiline = true;
        output.ReadOnly = true;
        output.ScrollBars = ScrollBars.Both;
        output.Dock = DockStyle.Fill;
        output.Font = new Font("Consolas", 10F);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 58,
            Padding = new Padding(12, 10, 12, 4)
        };
        buttons.Controls.Add(identify);
        buttons.Controls.Add(copy);

        Controls.Add(output);
        Controls.Add(status);
        Controls.Add(buttons);
    }

    private void Identify()
    {
        try
        {
            var matches = service.IdentifySelection();
            if (matches.Count == 0)
            {
                status.Text = "No hay objetos seleccionados en CorelDRAW.";
                output.Text = "Selecciona uno o m�s objetos y vuelve a intentar.";
                return;
            }

            var sb = new StringBuilder();
            foreach (var match in matches)
            {
                sb.AppendLine($"Objeto {match.Index}: {match.ObjectName}");
                sb.AppendLine($"  Tipo: {(match.IsEditableText ? "Texto editable" : "No editable")}");
                sb.AppendLine($"  Fuente: {match.FontName}");
                sb.AppendLine($"  Estilo: {match.FontStyle}");
                sb.AppendLine($"  Tama�o: {match.Size}");
                if (!string.IsNullOrWhiteSpace(match.Text))
                    sb.AppendLine($"  Texto: {match.Text.Replace("\r", " ").Replace("\n", " ")}");
                sb.AppendLine($"  Nota: {match.Note}");
                sb.AppendLine();
            }

            output.Text = sb.ToString();
            status.Text = $"Se analizaron {matches.Count} objeto(s).";
        }
        catch (Exception ex)
        {
            status.Text = "No se pudo leer la selecci�n.";
            output.Text = ex.Message;
        }
    }
}

