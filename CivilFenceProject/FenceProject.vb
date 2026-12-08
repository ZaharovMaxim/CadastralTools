Imports System.Collections.ObjectModel
Imports System.ComponentModel
Imports System.Net
Imports CadastralTools.StructureElement
Imports NetTopologySuite.Algorithm
Imports NetTopologySuite.Geometries
Imports Newtonsoft.Json
Public Class FenceProject
    Public Shared Function createFenceLineStructures(ByVal deskObject As String, ByVal tablePS As String, ByVal typeGeometry As StructureElement.typeGeometryObject, ByVal idStructures As String, ByVal propertiesPoint As Dictionary(Of String, String), ByVal handle As String) As StructureElement
        Dim result As StructureElement = New StructureElement
        result.Label = "Благоустройство и озеленение территории"
        result.NameClassObject = CadastralTools.StructureElement.classObject.LANDSCAPING
        result.TableObject = "Сетчатое ограждение автомобильной дороги"
        result.NameTypeObject = nameObject.ProjectPoint
        result.TypeGeometry = typeGeometry
        result.Description = deskObject
        result.TablePS = tablePS
        result.IdStructure = idStructures
        result.IdElement = Guid.NewGuid.ToString
        result.IdObject = handle
        Dim keyParamObject As String = ""
        If IsNothing(propertiesPoint) = False Then
            If propertiesPoint.Count > 0 Then
                If propertiesPoint.ContainsKey("LABEL") Then
                    propertiesPoint.Remove("LABEL")
                End If
                If propertiesPoint.ContainsKey("IDRNG") Then
                    propertiesPoint.Remove("IDRNG")
                End If
                If propertiesPoint.ContainsKey("LOCALID") Then
                    propertiesPoint.Remove("LOCALID")
                End If
                If propertiesPoint.ContainsKey("GLOBALID") Then
                    propertiesPoint.Remove("GLOBALID")
                End If
                If propertiesPoint.Count > 0 Then
                    keyParamObject = JsonValidator.convertDictionaryToJson(propertiesPoint)
                End If
            End If
        End If
        result.KeyParameter = keyParamObject
        Return result
    End Function
End Class
