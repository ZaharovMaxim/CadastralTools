Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Collections.Generic
Imports Newtonsoft.Json.Linq

''' <summary>
''' Клиент локального OpenAI-совместимого API Bionic.
''' </summary>
Public NotInheritable Class BionicApiClient
    Private Shared ReadOnly Http As New HttpClient() With {
        .Timeout = TimeSpan.FromMinutes(5)
    }

    Private Sub New()
    End Sub

    ''' <summary>Получает список доступных моделей через GET /models.</summary>
    Public Shared Function GetModels(baseUrl As String, Optional apiKey As String = Nothing) As List(Of String)
        Dim requestUri = BuildEndpoint(baseUrl, "models")
        Using request As New HttpRequestMessage(HttpMethod.Get, requestUri)
            AddAuthorization(request, apiKey)
            Using response = Http.SendAsync(request).GetAwaiter().GetResult()
                Dim responseText = response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
                EnsureSuccess(response, responseText)

                Dim json = JObject.Parse(responseText)
                Dim models As New List(Of String)
                Dim data = TryCast(json("data"), JArray)
                If data IsNot Nothing Then
                    For Each item As JToken In data
                        Dim id = item("id")
                        If id IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(id.ToString()) Then
                            models.Add(id.ToString())
                        End If
                    Next
                End If
                Return models
            End Using
        End Using
    End Function

    ''' <summary>Отправляет пользовательский текст через POST /chat/completions и возвращает ответ модели.</summary>
    Public Shared Function SendChatCompletion(baseUrl As String,
                                              model As String,
                                              prompt As String,
                                              Optional apiKey As String = Nothing) As String
        If String.IsNullOrWhiteSpace(model) Then Throw New ArgumentException("Не указана модель.", NameOf(model))
        If String.IsNullOrWhiteSpace(prompt) Then Throw New ArgumentException("Текст запроса не должен быть пустым.", NameOf(prompt))

        Dim requestUri = BuildEndpoint(baseUrl, "chat/completions")
        Dim payload As New JObject From {
            {"model", model.Trim()},
            {"messages", New JArray(New JObject From {{"role", "user"}, {"content", prompt}})},
            {"stream", False}
        }

        Using request As New HttpRequestMessage(HttpMethod.Post, requestUri)
            AddAuthorization(request, apiKey)
            request.Content = New StringContent(payload.ToString(Newtonsoft.Json.Formatting.None), Encoding.UTF8, "application/json")
            Using response = Http.SendAsync(request).GetAwaiter().GetResult()
                Dim responseText = response.Content.ReadAsStringAsync().GetAwaiter().GetResult()
                EnsureSuccess(response, responseText)

                Dim json = JObject.Parse(responseText)
                Dim choices = TryCast(json("choices"), JArray)
                If choices Is Nothing OrElse choices.Count = 0 Then
                    Throw New InvalidOperationException("Bionic вернул ответ без choices.")
                End If

                Dim message = choices(0)("message")
                Dim content = If(message Is Nothing, Nothing, message("content"))
                If content Is Nothing Then Throw New InvalidOperationException("В ответе Bionic отсутствует текст message.content.")
                Return content.ToString()
            End Using
        End Using
    End Function

    Private Shared Function BuildEndpoint(baseUrl As String, relativePath As String) As Uri
        If String.IsNullOrWhiteSpace(baseUrl) Then Throw New ArgumentException("Не указан Base URL Bionic.", NameOf(baseUrl))
        Dim normalized = baseUrl.Trim().TrimEnd("/"c)
        If Not normalized.EndsWith("/v1", StringComparison.OrdinalIgnoreCase) Then
            Throw New ArgumentException("Base URL должен оканчиваться на /v1 (адрес скопируйте из настроек Bionic).", NameOf(baseUrl))
        End If

        Dim baseUri As Uri = Nothing
        If Not Uri.TryCreate(normalized, UriKind.Absolute, baseUri) OrElse
            (baseUri.Scheme <> Uri.UriSchemeHttp AndAlso baseUri.Scheme <> Uri.UriSchemeHttps) Then
            Throw New ArgumentException("Base URL должен быть абсолютным HTTP- или HTTPS-адресом.", NameOf(baseUrl))
        End If
        Return New Uri(baseUri.AbsoluteUri.TrimEnd("/"c) & "/" & relativePath)
    End Function

    Private Shared Sub AddAuthorization(request As HttpRequestMessage, apiKey As String)
        If Not String.IsNullOrWhiteSpace(apiKey) Then
            request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", apiKey.Trim())
        End If
        request.Headers.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
    End Sub

    Private Shared Sub EnsureSuccess(response As HttpResponseMessage, responseText As String)
        If response.IsSuccessStatusCode Then Return
        Dim details = If(String.IsNullOrWhiteSpace(responseText), response.ReasonPhrase, responseText.Trim())
        If details IsNot Nothing AndAlso details.Length > 1200 Then details = details.Substring(0, 1200) & "…"
        Throw New HttpRequestException("Bionic ответил HTTP " & CInt(response.StatusCode).ToString() &
                                       " (" & response.ReasonPhrase & "): " & details)
    End Sub
End Class
