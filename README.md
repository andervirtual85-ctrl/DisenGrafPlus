# DiseñGraf+

Herramientas para trabajar con diseños y archivos CDR en Windows.

## Proyecto actual

`CorelFontIdentifier` es el primer módulo de Visual Studio para identificar la fuente de los objetos de texto editables seleccionados en CorelDRAW.

### Primera etapa

- Lee nombre de fuente, estilo y tamaño.
- Lee el texto seleccionado.
- Marca como no editables las curvas, imágenes y otros objetos.
- No modifica ni cierra el documento de CorelDRAW.

### Segunda etapa

Se agregará identificación aproximada para texto convertido a curvas y para imágenes PNG. En esos casos el resultado será una lista de candidatos, no una garantía de la fuente original.

## Ramas

- `main`: versión estable.
- `develop`: pruebas y nuevas funciones.

## Créditos

Modificado por Richard Llontop.
