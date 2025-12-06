// The goal of the Decorator pattern is to add behavior to OBJECTS (not classes) at RUN TIME (not compile time)
// How for objects only ? : 
// If functionality is added through inheritance , the functionality becomes added to all objects of class
// and not in run time but in compile time
// Decorator Pattern is an abstract class (base) which implements the component class in which we want to add the behavior 
// Plus, there is a composition association between this base and the component : 
// This association is what makes the behavior added to an object and not an entire class
// This base class is an abstract class which finally all decorators implement , the concrete decorators 
// add their desired logic + our target component main logic (through the composition object we have in the base class)

using Software.Design.Patterns.Proxy;

SMSService smsService = new ConcreteSMSService();
NotificationEmailDecorator notificationEmailDecorator = new NotificationEmailDecorator();

notificationEmailDecorator.SetObject(smsService);
Console.WriteLine(notificationEmailDecorator.SendSMS("123", "123", "123"));

// SetObject can also take another decorator containing the object forming recursive behavior
// This allowed us to add recursive behavior 
// like adding another responsibility to our added responsibility
// This pattern is like wrapping a box with a gift box and then wrapping our gift box with a decoration
// the pattern is a recursive wrapper for functionalities
AbstractDecorator notificationEmailDecorator2 = new NotificationWhatsappDecorator();
notificationEmailDecorator2.SetObject(notificationEmailDecorator);
Console.WriteLine(notificationEmailDecorator2.SendSMS("321","321","321"));
