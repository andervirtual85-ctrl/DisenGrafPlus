using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;

namespace DisenGraf.CorelFontIdentifier;

/// <summary>
/// Reads the current CorelDRAW selection through its COM automation object.
/// It intentionally does not modify the document.
/// </summary>
public sealed class CorelFontService
{
    // CorelDRAW uses the application major version in its ProgID:
    // 2022 = 24, 2018 = 20, X7 = 17.
    private static readonly int[] KnownVersions =
        [27, 26, 25, 24, 23, 22, 21, 20, 19, 18, 17];

    public IReadOnlyList<FontMatch> IdentifySelection()
    {
        object? appObject = ConnectToCorel();
        if (appObject is null)
            throw new InvalidOperationException(
                "No se encontr� CorelDRAW instalado (se probaron las versiones 2017-2026).");
        dynamic app = appObject;

        try
        {
            app.Visible = true;
            dynamic selection = app.ActiveSelection;
            int count = Convert.ToInt32(selection.Shapes.Count, CultureInfo.InvariantCulture);
            if (count == 0)
                return [];

            var results = new List<FontMatch>(count);
            for (int i = 1; i <= count; i++)
            {
                dynamic shape = selection.Shapes[i];
                int shapeType = Convert.ToInt32(shape.Type, CultureInfo.InvariantCulture);
                string name = SafeString(() => shape.Name, $"Objeto {i}");

                // cdrTextShape = 6 in CorelDRAW's object model.
                if (shapeType != 6)
                {
                    results.Add(new FontMatch(
                        i, name, false, "-", "-", "-", "",
                        "No es texto editable; puede ser curva, imagen u otro objeto."));
                    continue;
                }

                dynamic text = shape.Text;
                dynamic font = text.FontProperties;
                string fontName = SafeString(() => font.Name, "Mixta o no disponible");
                string fontStyle = SafeString(() => font.Style, "Mixto o no disponible");
                string fontSize = SafeNumber(() => font.Size, "Mixto o no disponible");
                string contents = SafeString(() => text.Story.Text, "");

                results.Add(new FontMatch(
                    i, name, true, fontName, fontStyle, fontSize, contents,
                    "Fuente le�da directamente desde CorelDRAW."));
            }

            return results;
        }
        finally
        {
            // Do not close CorelDRAW: it belongs to the user.
            if (Marshal.IsComObject(app))
                Marshal.FinalReleaseComObject(app);
        }
    }

    private static object? ConnectToCorel()
    {
        foreach (int version in KnownVersions)
        {
            string progId = $"CorelDRAW.Application.{version}";
            Type? type = Type.GetTypeFromProgID(progId, throwOnError: false);
            if (type is null)
                continue;

            try
            {
                // Activator connects through the registered CorelDRAW COM server.
                return Activator.CreateInstance(type);
            }
            catch (COMException)
            {
                // Try the next installed Corel version.
            }
        }

        return null;
    }

    private static string SafeString(Func<object?> getter, string fallback)
    {
        try
        {
            object? value = getter();
            string? text = Convert.ToString(value, CultureInfo.InvariantCulture);
            return string.IsNullOrWhiteSpace(text) ? fallback : text;
        }
        catch
        {
            return fallback;
        }
    }

    private static string SafeNumber(Func<object?> getter, string fallback)
    {
        try
        {
            object? value = getter();
            if (value is null)
                return fallback;
            return Convert.ToDouble(value, CultureInfo.InvariantCulture)
                .ToString("0.##", CultureInfo.InvariantCulture) + " pt";
        }
        catch
        {
            return fallback;
        }
    }
}

