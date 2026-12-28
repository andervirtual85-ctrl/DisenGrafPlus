# Identificador de letras para CorelDRAW

Prototipo de Windows Forms en C# para leer la fuente del objeto seleccionado en CorelDRAW sin modificar el documento.

## Primera etapa

- Detecta texto art�stico y texto de p�rrafo editable.
- Lee nombre de fuente, estilo, tama�o y contenido.
- Marca como no editable los objetos que son curvas, im�genes u otros tipos.
- No cierra CorelDRAW ni guarda cambios.

## Compilar

Requiere Visual Studio 2022 o el SDK de .NET 8 con el componente **Desktop development with .NET**. CorelDRAW debe estar instalado y registrado para automatizaci�n COM.

```powershell
dotnet build CorelFontIdentifier.csproj -c Release
```

La segunda etapa agregar� candidatos de fuente para curvas y PNG. En esos casos el resultado ser� aproximado, porque Corel no conserva el nombre de la fuente despu�s de convertir el texto a curvas o rasterizarlo.

