using System.Diagnostics;
namespace SampleAppPractice.Models;

public class SmtpClientt :ISmtpClient
{
    private readonly SmtpSettings _settings;

    public SmtpClientt(SmtpSettings settings)
    {
        _settings = settings;
    }

    public void Send(SmtpMessage smtpMessage)
    {
        Debug.WriteLine("Message sent by SmtpClient.");
    }
}

