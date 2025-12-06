namespace Software.Design.Patterns.Proxy;

public class NotificationWhatsappDecorator : AbstractDecorator
{
    public override string SendSMS(string customerId, string mobile, string sms)
    {
        // Add email notification logic here
        string returnValue = $"Sent Whatsapp for customer {customerId}\n";
        returnValue += base.SendSMS(customerId, mobile, sms);
        return returnValue;
    }
    
}