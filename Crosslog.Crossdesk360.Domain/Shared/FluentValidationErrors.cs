using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Domain.Shared
{
    public class FluentValidationErrors
    {
        public static readonly MessageResult Required = new MessageResult("FLUENTVALIDATION.REQUIRED", "{{field}} is required");
        public static readonly MessageResult FirstNameRequired = new MessageResult("FLUENTVALIDATION.FIRSTNAMEREQ", "First Name is required");
        public static readonly MessageResult LastNameRequired = new MessageResult("FLUENTVALIDATION.LASTNAMEREQ", "Last Name is required");
        public static readonly MessageResult EmailRequired = new MessageResult("FLUENTVALIDATION.EMAILREQ", "Email is required");
        public static readonly MessageResult InvalidEmail = new MessageResult("FLUENTVALIDATION.INVALIDEMAIL", "Invalid Email Address");
        public static readonly MessageResult PhoneNoRequired = new MessageResult("FLUENTVALIDATION.PHONENOREQ", "Phone Number is required");
        public static readonly MessageResult RoleRequired = new MessageResult("FLUENTVALIDATION.ROLEREQ", "At least one role is required");
        public static readonly MessageResult CustomerRequired = new MessageResult("FLUENTVALIDATION.CUSTOMERREQ", "At least one customer is required");
        public static readonly MessageResult TokenRequired = new MessageResult("FLUENTVALIDATION.TOKENREQ", "Token is required");
        public static readonly MessageResult PasswordRequired = new MessageResult("FLUENTVALIDATION.PASSWORDREQ", "Password is required");
        public static readonly MessageResult UserIdRequired = new MessageResult("FLUENTVALIDATION.USERIDREQ", "A valid user Id is required.");
        public static readonly MessageResult CallbackAppRequired = new MessageResult("FLUENTVALIDATION.CALLBACKAPPREQ", "Callback application is required");
        public static readonly MessageResult InvitationIdRequired = new MessageResult("FLUENTVALIDATION.INVITATIONIDREQ", "Invitation id is required.");
        public static readonly MessageResult RoleNameRequired = new MessageResult("FLUENTVALIDATION.ROLENAMEREQ", "Role Name is required.");
        public static readonly MessageResult RoleIdRequired = new MessageResult("FLUENTVALIDATION.ROLEIDREQ", "Role Id is required.");
        public static readonly MessageResult LocLabelCodeRequired = new MessageResult("FLUENTVALIDATION.LOCLABELCODEREQ", "Localization Label Code is required.");
        public static readonly MessageResult ApplicationIdRequired = new MessageResult("FLUENTVALIDATION.APPLICATIONIDREQ", "Application Id required.");
        public static readonly MessageResult TranslationRequired = new MessageResult("FLUENTVALIDATION.TRANSLATIONREQ", "At least one translation is required");
        public static readonly MessageResult LocLabelIdRequired = new MessageResult("FLUENTVALIDATION.LOCLABELIDREQ", "Localization Label Id is required.");
        public static readonly MessageResult WarehouseIdRequired = new MessageResult("FLUENTVALIDATION.WAREHOUSEIDREQ", "WarehouseId is required.");
        public static readonly MessageResult IdentifierRequired = new MessageResult("FLUENTVALIDATION.IDENTIFIERREQ", "Identifier is required.");

    }
}
