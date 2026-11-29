Imports System
Imports System.Collections.Generic
Imports System.Net.Http
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks

Namespace Melipayamak
    Public Class RestClient
        Implements IDisposable
        Private ReadOnly _httpClient As HttpClient
        Private ReadOnly _username, _password As String
        Private ReadOnly _ownsHttpClient As Boolean

        Private Shared ReadOnly SEND_EP As String = "https://rest.payamak-panel.com/api/SendSMS/"
        Private Shared ReadOnly SMART_EP As String = "https://rest.payamak-panel.com/api/SmartSMS/"
        Private Shared ReadOnly SHARED_EP As String = "https://rest.payamak-panel.com/api/ShareService/"
        Private Shared ReadOnly VOICE_EP As String = "https://rest.payamak-panel.com/api/Voice/"

        Public Sub New(username As String, password As String)
            Me.New(username, password, New HttpClient(), True)
        End Sub

        Public Sub New(username As String, password As String, httpClient As HttpClient)
            Me.New(username, password, httpClient, False)
        End Sub

        Private Sub New(username As String, password As String, httpClient As HttpClient, ownsHttpClient As Boolean)
            _username = If(username, CSharpImpl.__Throw(Of String)(New ArgumentNullException("username")))
            _password = If(password, CSharpImpl.__Throw(Of String)(New ArgumentNullException("password")))
            _httpClient = If(httpClient, CSharpImpl.__Throw(Of HttpClient)(New ArgumentNullException(NameOf(httpClient))))
            _ownsHttpClient = ownsHttpClient

            If String.IsNullOrWhiteSpace(_username) Then Throw New ArgumentException("Username is required.")

            If String.IsNullOrWhiteSpace(_password) Then Throw New ArgumentException("Password is required.")
        End Sub


        Private Async Function PostAsync(Of T)(baseAddress As String, func As String, payload As Dictionary(Of String, Object), cancellationToken As CancellationToken) As Task(Of T)
            Dim url = baseAddress.TrimEnd("/"c) & "/" & func

            Dim requestPayload = New Dictionary(Of String, Object)(payload) From {
    {"username", _username},
    {"password", _password}
}

            Dim json = Text.Json.JsonSerializer.Serialize(requestPayload)

            Using content = New StringContent(json, Encoding.UTF8, "application/json")
                Using response = Await _httpClient.PostAsync(url, content, cancellationToken).ConfigureAwait(False)
                    Dim responseBody = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    response.EnsureSuccessStatusCode()

                    ' Support APIs with different data models so that consumer can deserialize itself
                    If GetType(T) Is GetType(String) Then Return CObj(responseBody)

                    Return If(Text.Json.JsonSerializer.Deserialize(Of T)(responseBody), CSharpImpl.__Throw(Of T)(New InvalidOperationException("API response deserialization returned null.")))
                End Using
            End Using
        End Function

        Public Sub Dispose() Implements IDisposable.Dispose
            If _ownsHttpClient Then _httpClient.Dispose()
        End Sub



        Public Function SendSMSAsync([to] As String, from As String, text As String, Optional isflash As Boolean = False, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"to", [to]},
    {"from", from},
    {"text", text},
    {"isflash", isflash}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "SendSMS", payload, cancellationToken)
        End Function


        Public Function SendSMS([to] As String, from As String, text As String, Optional isflash As Boolean = False) As Melipayamak.RestResponse
            Return SendSMSAsync([to], from, text, isflash).GetAwaiter().GetResult()
        End Function




        Public Function GetCreditAsync(Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
            }

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "GetCredit", payload, cancellationToken)
        End Function


        Public Function GetCredit() As Melipayamak.RestResponse
            Return GetCreditAsync().GetAwaiter().GetResult()
        End Function




        Public Function SendOtpAsync([to] As String, from As String, code As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
                {"to", [to]},
                {"from", from},
                {"code", code}
            }

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "SendOTP", payload, cancellationToken)
        End Function


        Public Function SendOtp([to] As String, from As String, code As String) As Melipayamak.RestResponse
            Return SendOtpAsync([to], from, code).GetAwaiter().GetResult()
        End Function



        Public Function SendMultipleSmsAsync(from As String, [to] As String(), text As String(), Optional cancellationToken As CancellationToken = Nothing) As Task(Of String)
            ' sample data validation for invoker
            If [to].Length <> text.Length Then Throw New ArgumentException("The number of recipients must match the number of texts.")

            Dim payload = New Dictionary(Of String, Object) From {
    {"from", from},
    {"to", [to]},
    {"text", text}
}

            Return PostAsync(Of String)(SEND_EP, "SendMultipleSMS", payload, cancellationToken)
        End Function


        Public Function SendMultipleSms(from As String, [to] As String(), text As String()) As String
            Return SendMultipleSmsAsync(from, [to], text).GetAwaiter().GetResult()
        End Function





        Public Function SendScheduleAsync([to] As String, from As String, text As String, scheduleDate As Date, period As Integer, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"to", [to]},
    {"from", from},
    {"text", text},
    {"scheduleDate", scheduleDate},
    {"period", period}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "SendSchedule", payload, cancellationToken)
        End Function


        Public Function SendSchedule([to] As String, from As String, text As String, scheduleDate As Date, period As Integer) As Melipayamak.RestResponse
            Return SendScheduleAsync([to], from, text, scheduleDate, period).GetAwaiter().GetResult()
        End Function





        Public Function GetScheduleAsync(scheduleId As Integer, Optional cancellationToken As CancellationToken = Nothing) As Task(Of String)
            Dim payload = New Dictionary(Of String, Object) From {
    {"scheduleId", scheduleId}
}

            Return PostAsync(Of String)(SEND_EP, "GetSchedule", payload, cancellationToken)
        End Function


        Public Function GetSchedule(scheduleId As Integer) As String
            Return GetScheduleAsync(scheduleId).GetAwaiter().GetResult()
        End Function






        Public Function GetDeliveriesAsync(recID As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"recID", recID}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "GetDeliveries", payload, cancellationToken)
        End Function


        Public Function GetDeliveries(recID As String) As Melipayamak.RestResponse
            Return GetDeliveriesAsync(recID).GetAwaiter().GetResult()
        End Function






        Public Function GetNewDeliveriesAsync(recIDs As String(), Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"recID", recIDs}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "GetNewDeliveries", payload, cancellationToken)
        End Function


        Public Function GetNewDeliveries(recIDs As String()) As Melipayamak.RestResponse
            Return GetNewDeliveriesAsync(recIDs).GetAwaiter().GetResult()
        End Function






        Public Function GetDeliveries2Async(recID As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"recID", recID}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "GetDeliveries2", payload, cancellationToken)
        End Function


        Public Function GetDeliveries2(recID As String) As Melipayamak.RestResponse
            Return GetDeliveries2Async(recID).GetAwaiter().GetResult()
        End Function






        Public Function GetMessagesAsync(location As Integer, from As String, index As Integer, count As Integer, Optional cancellationToken As CancellationToken = Nothing) As Task(Of String)
            Dim payload = New Dictionary(Of String, Object) From {
    {"location", location},
    {"from", from},
    {"index", index},
    {"count", count}
}

            Return PostAsync(Of String)(SEND_EP, "GetMessages", payload, cancellationToken)
        End Function


        Public Function GetMessages(location As Integer, from As String, index As Integer, count As Integer) As String
            Return GetMessagesAsync(location, from, index, count).GetAwaiter().GetResult()
        End Function





        Public Function GetInboxCountAsync(isRead As Boolean, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"isRead", isRead}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "GetInboxCount", payload, cancellationToken)
        End Function


        Public Function GetInboxCount(isRead As Boolean) As Melipayamak.RestResponse
            Return GetInboxCountAsync(isRead).GetAwaiter().GetResult()
        End Function






        Public Function GetUserNumbersAsync(Optional cancellationToken As CancellationToken = Nothing) As Task(Of String)
            Dim payload = New Dictionary(Of String, Object) From {
            }

            Return PostAsync(Of String)(SEND_EP, "GetUserNumbers", payload, cancellationToken)
        End Function


        Public Function GetUserNumbers() As String
            Return GetUserNumbersAsync().GetAwaiter().GetResult()
        End Function






        Public Function GetCredit2Async(Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
            }

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "GetCredit2", payload, cancellationToken)
        End Function


        Public Function GetCredit2() As Melipayamak.RestResponse
            Return GetCredit2Async().GetAwaiter().GetResult()
        End Function






        Public Function GetBasePriceAsync(Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
            }

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "GetBasePrice", payload, cancellationToken)
        End Function


        Public Function GetBasePrice() As Melipayamak.RestResponse
            Return GetBasePriceAsync().GetAwaiter().GetResult()
        End Function






        Public Function GetSmsPriceAsync(irancellCount As Integer, mciCount As Integer, from As String, text As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"text", text},
    {"from", from},
    {"irancellCount", irancellCount},
    {"mciCount", mciCount}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "GetSmsPrice", payload, cancellationToken)
        End Function


        Public Function GetSmsPrice(irancellCount As Integer, mciCount As Integer, from As String, text As String) As Melipayamak.RestResponse
            Return GetSmsPriceAsync(irancellCount, mciCount, from, text).GetAwaiter().GetResult()
        End Function





        Public Function BaseServiceNumberAsync([to] As String, text As String, bodyId As Integer, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"to", [to]},
    {"text", text},
    {"bodyId", bodyId}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "BaseServiceNumber", payload, cancellationToken)
        End Function


        Public Function BaseServiceNumber([to] As String, text As String, bodyId As Integer) As Melipayamak.RestResponse
            Return BaseServiceNumberAsync([to], text, bodyId).GetAwaiter().GetResult()
        End Function






        Public Function BaseServiceNumberScheduleAsync([to] As String, text As String, bodyId As Integer, scheduleDate As Date, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"text", text},
    {"to", [to]},
    {"bodyId", bodyId},
    {"scheduleDate", scheduleDate}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SEND_EP, "BaseServiceNumberSchedule", payload, cancellationToken)
        End Function


        Public Function BaseServiceNumberSchedule([to] As String, text As String, bodyId As Integer, scheduleDate As Date) As Melipayamak.RestResponse
            Return BaseServiceNumberScheduleAsync([to], text, bodyId, scheduleDate).GetAwaiter().GetResult()
        End Function






        Public Function SendSmartSmsAsync([to] As String, from As String, text As String, fromSupportOne As String, fromSupportTwo As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"to", [to]},
    {"from", from},
    {"text", text},
    {"fromSupportOne", fromSupportOne},
    {"fromSupportTwo", fromSupportTwo}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SMART_EP, "Send", payload, cancellationToken)
        End Function


        Public Function SendSmartSms([to] As String, from As String, text As String, fromSupportOne As String, fromSupportTwo As String) As Melipayamak.RestResponse
            Return SendSmartSmsAsync([to], from, text, fromSupportOne, fromSupportTwo).GetAwaiter().GetResult()
        End Function






        Public Function SendMultipleSmartSmsAsync([to] As String(), from As String, text As String(), fromSupportOne As String, fromSupportTwo As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of String)
            Dim payload = New Dictionary(Of String, Object) From {
    {"to", [to]},
    {"from", from},
    {"text", text},
    {"fromSupportOne", fromSupportOne},
    {"fromSupportTwo", fromSupportTwo}
}

            Return PostAsync(Of String)(SMART_EP, "SendMultiple", payload, cancellationToken)
        End Function


        Public Function SendMultipleSmartSms([to] As String(), from As String, text As String(), fromSupportOne As String, fromSupportTwo As String) As String
            Return SendMultipleSmartSmsAsync([to], from, text, fromSupportOne, fromSupportTwo).GetAwaiter().GetResult()
        End Function





        Public Function GetDeliveries2SmartSmsAsync(id As Integer, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"Id", id}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SMART_EP, "GetDeliveries2", payload, cancellationToken)
        End Function


        Public Function GetDeliveries2SmartSms(id As Integer) As Melipayamak.RestResponse
            Return GetDeliveries2SmartSmsAsync(id).GetAwaiter().GetResult()
        End Function





        Public Function GetDeliveriesSmartSmsAsync(ids As Integer(), Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"Ids", ids}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SMART_EP, "GetDeliveries", payload, cancellationToken)
        End Function


        Public Function GetDeliveriesSmartSms(ids As Integer()) As Melipayamak.RestResponse
            Return GetDeliveriesSmartSmsAsync(ids).GetAwaiter().GetResult()
        End Function






        Public Function AddBodyAsync(title As String, body As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"title", title},
    {"body", body}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SHARED_EP, "AddBody", payload, cancellationToken)
        End Function


        Public Function AddBody(title As String, body As String) As Melipayamak.RestResponse
            Return AddBodyAsync(title, body).GetAwaiter().GetResult()
        End Function






        Public Function EditBodyAsync(bodyId As Integer, title As String, body As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"bodyId", bodyId},
    {"title", title},
    {"body", body}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SHARED_EP, "EditBody", payload, cancellationToken)
        End Function


        Public Function EditBody(bodyId As Integer, title As String, body As String) As Melipayamak.RestResponse
            Return EditBodyAsync(bodyId, title, body).GetAwaiter().GetResult()
        End Function






        Public Function DeleteBodyAsync(bodyId As Integer, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"bodyId", bodyId}
}

            Return PostAsync(Of Melipayamak.RestResponse)(SHARED_EP, "DeleteBody", payload, cancellationToken)
        End Function


        Public Function DeleteBody(bodyId As Integer) As Melipayamak.RestResponse
            Return DeleteBodyAsync(bodyId).GetAwaiter().GetResult()
        End Function





        Public Function GetBodiesAsync(keyword As String, status As Integer, Optional cancellationToken As CancellationToken = Nothing) As Task(Of String)
            Dim payload = New Dictionary(Of String, Object) From {
    {"keyword", keyword},
    {"status", status}
}

            Return PostAsync(Of String)(SHARED_EP, "GetBodies", payload, cancellationToken)
        End Function


        Public Function GetBodies(keyword As String, status As Integer) As String
            Return GetBodiesAsync(keyword, status).GetAwaiter().GetResult()
        End Function





        Public Function SendSpeechTextAsync([to] As String, text As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"to", [to]},
    {"text", text}
}

            Return PostAsync(Of Melipayamak.RestResponse)(VOICE_EP, "SendSpeechText", payload, cancellationToken)
        End Function


        Public Function SendSpeechText([to] As String, text As String) As Melipayamak.RestResponse
            Return SendSpeechTextAsync([to], text).GetAwaiter().GetResult()
        End Function






        Public Function SendVoiceOtpAsync([to] As String, code As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"to", [to]},
    {"code", code}
}

            Return PostAsync(Of Melipayamak.RestResponse)(VOICE_EP, "SendVoiceOtp", payload, cancellationToken)
        End Function


        Public Function SendVoiceOtp([to] As String, code As String) As Melipayamak.RestResponse
            Return SendVoiceOtpAsync([to], code).GetAwaiter().GetResult()
        End Function






        Public Function SendSMSWithSpeechTextAsync([to] As String, from As String, smsBody As String, speechBody As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"to", [to]},
    {"from", from},
    {"smsBody", smsBody},
    {"speechBody", speechBody}
}

            Return PostAsync(Of Melipayamak.RestResponse)(VOICE_EP, "SendSMSWithSpeechText", payload, cancellationToken)
        End Function


        Public Function SendSMSWithSpeechText([to] As String, from As String, smsBody As String, speechBody As String) As Melipayamak.RestResponse
            Return SendSMSWithSpeechTextAsync([to], from, smsBody, speechBody).GetAwaiter().GetResult()
        End Function






        Public Function SendSMSWithSpeechTextBySchduleDateAsync([to] As String, from As String, smsBody As String, speechBody As String, scheduleDate As Date, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
     {"to", [to]},
    {"from", from},
    {"smsBody", smsBody},
    {"speechBody", speechBody},
    {"scheduleDate", scheduleDate}
}

            Return PostAsync(Of Melipayamak.RestResponse)(VOICE_EP, "SendSMSWithSpeechTextBySchduleDate", payload, cancellationToken)
        End Function


        Public Function SendSMSWithSpeechTextBySchduleDate([to] As String, from As String, smsBody As String, speechBody As String, scheduleDate As Date) As Melipayamak.RestResponse
            Return SendSMSWithSpeechTextBySchduleDateAsync([to], from, smsBody, speechBody, scheduleDate).GetAwaiter().GetResult()
        End Function






        Public Function GetSendSpeechTextStatusAsync(recId As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"recId", recId}
}

            Return PostAsync(Of Melipayamak.RestResponse)(VOICE_EP, "GetSendSpeechTextStatus", payload, cancellationToken)
        End Function


        Public Function GetSendSpeechTextStatus(recId As String) As Melipayamak.RestResponse
            Return GetSendSpeechTextStatusAsync(recId).GetAwaiter().GetResult()
        End Function





        Public Function GetSendSpeechTextStatusesAsync(recIds As String(), Optional cancellationToken As CancellationToken = Nothing) As Task(Of String)
            Dim payload = New Dictionary(Of String, Object) From {
    {"recIds", recIds}
}

            Return PostAsync(Of String)(VOICE_EP, "GetSendSpeechTextStatuses", payload, cancellationToken)
        End Function


        Public Function GetSendSpeechTextStatuses(recIds As String()) As String
            Return GetSendSpeechTextStatusesAsync(recIds).GetAwaiter().GetResult()
        End Function






        Public Function GetSendSMSWithSpeechTextStatusAsync(recId As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of String)
            Dim payload = New Dictionary(Of String, Object) From {
    {"recId", recId}
}

            Return PostAsync(Of String)(VOICE_EP, "GetSendSMSWithSpeechTextStatus", payload, cancellationToken)
        End Function


        Public Function GetSendSMSWithSpeechTextStatus(recId As String) As String
            Return GetSendSMSWithSpeechTextStatusAsync(recId).GetAwaiter().GetResult()
        End Function






        Public Function SendBulkSpeechTextAsync(title As String, body As String, receivers As String, DateToSend As Date, RepeatCount As Integer, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"title", title},
    {"body", body},
    {"receivers", receivers},
    {"DateToSend", DateToSend},
    {"RepeatCount", RepeatCount}
}

            Return PostAsync(Of Melipayamak.RestResponse)(VOICE_EP, "SendBulkSpeechText", payload, cancellationToken)
        End Function


        Public Function SendBulkSpeechText(title As String, body As String, receivers As String, DateToSend As Date, RepeatCount As Integer) As Melipayamak.RestResponse
            Return SendBulkSpeechTextAsync(title, body, receivers, DateToSend, RepeatCount).GetAwaiter().GetResult()
        End Function






        Public Function SendBulkVoiceSMSAsync(title As String, voiceFileId As Integer, receivers As String, DateToSend As Date, repeatCount As Integer, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"title", title},
    {"voiceFileId", voiceFileId},
    {"receivers", receivers},
    {"DateToSend", DateToSend},
    {"repeatCount", repeatCount}
}

            Return PostAsync(Of Melipayamak.RestResponse)(VOICE_EP, "SendBulkVoiceSMS", payload, cancellationToken)
        End Function


        Public Function SendBulkVoiceSMS(title As String, voiceFileId As Integer, receivers As String, DateToSend As Date, repeatCount As Integer) As Melipayamak.RestResponse
            Return SendBulkVoiceSMSAsync(title, voiceFileId, receivers, DateToSend, repeatCount).GetAwaiter().GetResult()
        End Function






        Public Function UploadVoiceFileAsync(title As String, base64StringFile As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"title", title},
    {"base64StringFile", base64StringFile}
}

            Return PostAsync(Of Melipayamak.RestResponse)(VOICE_EP, "UploadVoiceFile", payload, cancellationToken)
        End Function


        Public Function UploadVoiceFile(title As String, base64StringFile As String) As Melipayamak.RestResponse
            Return UploadVoiceFileAsync(title, base64StringFile).GetAwaiter().GetResult()
        End Function





        Public Function UploadVoiceFileByteAsync(title As String, file As String, Optional cancellationToken As CancellationToken = Nothing) As Task(Of Melipayamak.RestResponse)
            Dim payload = New Dictionary(Of String, Object) From {
    {"title", title},
    {"file", file}
}

            Return PostAsync(Of Melipayamak.RestResponse)(VOICE_EP, "UploadVoiceFileByte", payload, cancellationToken)
        End Function


        Public Function UploadVoiceFileByte(title As String, file As String) As Melipayamak.RestResponse
            Return UploadVoiceFileByteAsync(title, file).GetAwaiter().GetResult()
        End Function

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal throw statements")>
            Shared Function __Throw(Of T)(ByVal e As Exception) As T
                Throw e
            End Function
        End Class

    End Class
End Namespace
