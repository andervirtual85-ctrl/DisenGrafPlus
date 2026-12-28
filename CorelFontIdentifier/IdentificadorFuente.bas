Attribute VB_Name = "IdentificadorFuente"
Option Explicit

' Dise�Graf+ - Identificador de fuente para CorelDRAW
' Primera etapa: identifica texto editable seleccionado.
' No modifica el documento.

Public Sub IdentificarFuenteSeleccionada()
    Dim sh As Shape
    Dim resultado As String
    Dim cantidad As Long

    If ActiveSelection.Shapes.Count = 0 Then
        MsgBox "Selecciona uno o m�s objetos en CorelDRAW.", vbInformation, "Dise�Graf+"
        Exit Sub
    End If

    For Each sh In ActiveSelection.Shapes
        cantidad = cantidad + 1
        resultado = resultado & "Objeto " & CStr(cantidad) & ": " & NombreObjeto(sh) & vbCrLf

        If sh.Type = cdrTextShape Then
            resultado = resultado & "  Tipo: texto editable" & vbCrLf
            resultado = resultado & "  Fuente: " & ValorSeguroFuente(sh) & vbCrLf
            resultado = resultado & "  Tama�o: " & ValorSeguroTamano(sh) & vbCrLf
            resultado = resultado & "  Texto: " & TextoSeguro(sh) & vbCrLf
        Else
            resultado = resultado & "  Tipo: no editable (curva, imagen u otro objeto)" & vbCrLf
            resultado = resultado & "  Nota: para curvas o PNG se agregar� la identificaci�n aproximada." & vbCrLf
        End If

        resultado = resultado & vbCrLf
    Next sh

    MsgBox resultado, vbInformation, "Dise�Graf+ - Identificador de letras"
End Sub

Private Function NombreObjeto(ByVal sh As Shape) As String
    On Error GoTo SinNombre
    If Len(sh.Name) > 0 Then
        NombreObjeto = sh.Name
    Else
        NombreObjeto = "Sin nombre"
    End If
    Exit Function
SinNombre:
    NombreObjeto = "Sin nombre"
End Function

Private Function ValorSeguroFuente(ByVal sh As Shape) As String
    On Error GoTo Mixta
    ValorSeguroFuente = CStr(sh.Text.FontProperties.Name)
    If Len(Trim$(ValorSeguroFuente)) = 0 Then GoTo Mixta
    Exit Function
Mixta:
    ValorSeguroFuente = "Mixta o no disponible"
End Function

Private Function ValorSeguroTamano(ByVal sh As Shape) As String
    On Error GoTo Mixto
    ValorSeguroTamano = Format$(CDbl(sh.Text.FontProperties.Size), "0.##") & " pt"
    Exit Function
Mixto:
    ValorSeguroTamano = "Mixto o no disponible"
End Function

Private Function TextoSeguro(ByVal sh As Shape) As String
    On Error GoTo SinTexto
    TextoSeguro = Replace$(Replace$(CStr(sh.Text.Story), vbCr, " "), vbLf, " ")
    Exit Function
SinTexto:
    TextoSeguro = "No disponible"
End Function

