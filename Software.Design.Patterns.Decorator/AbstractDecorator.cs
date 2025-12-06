namespace Software.Design.Patterns.Proxy;

// Class must be Abstract
public abstract class AbstractDecorator : SMSService
{
    
    public SMSService _smsService;

    // This is the most important association
    // This is what makes the added behavior specific for an object
    // and not the entire class (only for the added object)
    public void SetObject(SMSService smsService)
    {
            _smsService = smsService;
    }

    public override string SendSMS(string customerId, string mobile, string sms)
    {
        if (_smsService == null)
            throw new NullReferenceException();
        return _smsService.SendSMS(customerId, mobile, sms);
    }
}