using Crosslog.Crossdesk360.Common.Shared;

namespace Crosslog.Crossdesk360.Domain.Shared
{
    public static class SuccessResult
    {
        public static readonly MessageResult LocalizationAdded = new MessageResult("SuccessResult.LocalizationAdded", "Localization Added Successfully");
        public static readonly MessageResult LoginSuccessfully = new MessageResult("SuccessResult.LoginSuccessfully", "Login Successfully");
        public static readonly MessageResult UserDeleted = new MessageResult("SuccessResult.UserDeleted", "User Deleted Successfully");
        public static readonly MessageResult UserRegistrationSuccessfully = new MessageResult("SuccessResult.UserRegistrationSuccessfully", "User Registration Successfully");
        public static readonly MessageResult UserLocked = new MessageResult("SuccessResult.UserLocked", "User Locked Successfully");
        public static readonly MessageResult UserUpdated = new MessageResult("SuccessResult.UserUpdated", "User Updated Successfully");
        public static readonly MessageResult PasswordReset = new MessageResult("SuccessResult.PasswordReset", "Password Reset Successfully");
        public static readonly MessageResult Sent2FAToken = new MessageResult("SuccessResult.Sent2FAToken", "Two factor authentication token successfully sent");
        public static readonly MessageResult Updated2FAStatus = new MessageResult("SuccessResult.Updated2FAStatus", "User Two factor authentication status changed successfully");
        public static readonly MessageResult TokenVerified = new MessageResult("SuccessResult.TokenVerified", "Token verified successfully");
        public static readonly MessageResult UserCreated = new MessageResult("SuccessResult.UserCreated", "User Created Succssfully");
        public static readonly MessageResult TokenValidated = new MessageResult("SuccessResult.TokenValidated", "Token is validated Succssfully");
        public static readonly MessageResult ResetLink = new MessageResult("SuccessResult.ResetLink", "Password reset email sent to your register email");
        public static readonly MessageResult LocalizationUpdated = new MessageResult("SuccessResult.LocalizationUpdated", "Translation Updated Successfully");
        public static readonly MessageResult LocalizationDeleted = new MessageResult("SuccessResult.LocalizationDeleted", "Translation Deleted Successfully");
        public static readonly MessageResult EmailSent = new MessageResult("SuccessResult.EmailSent", "Email Sent Successfully");
        public static readonly MessageResult RoleUpdated = new MessageResult("SuccessResult.RoleUpdated", "Role Updated Successfully");
        public static readonly MessageResult RolePermissionSaved = new MessageResult("SuccessResult.RolePermissionSaved", "Role Permissions has been saved");
        public static readonly MessageResult RoleAdded = new MessageResult("SuccessResult.RoleAdded", "Role Added Successfully");
        public static readonly MessageResult RoleDeleted = new MessageResult("SuccessResult.RoleDeleted", "Role Deleted Successfully");
        public static readonly MessageResult LoggedOut = new MessageResult("SuccessResult.LoggedOut", "Logged Out Successfully");
        public static readonly MessageResult FinishParceling = new MessageResult("SuccessResult.FinishParceling", "Parceling completed.");
        public static readonly MessageResult MenuAdded = new MessageResult("SuccessResult.MenuAdded", "Menu Added Successfully");
        public static readonly MessageResult MenuUpdated = new MessageResult("SuccessResult.MenuUpdated", "Menu Updated Successfully");
        public static readonly MessageResult MenuDeleted = new MessageResult("SuccessResult.MenuDeleted", "Menu Deleted Successfully");
        public static readonly MessageResult OrderUnLocked = new MessageResult("SuccessResult.ORDER.UNLOCKED", "Order unlocked");
        public static readonly MessageResult OrderLocked = new MessageResult("SuccessResult.ORDER.LOCKED", "Order locked");
        public static readonly MessageResult OrderSaved = new MessageResult("SuccessResult.ORDER.SAVED", "Order Saved Successfully");

        public static readonly MessageResult CollectOrderTaken = new MessageResult("EASYCOLIS.COLLECT.ORDERTAKEN", @"Your order has been taken into account and will be delivered to you as soon as possible at the warehouse: <br><br>{warehouse_name}<br>{address}<br>{postal_code} {city}");
        public static readonly MessageResult CollectionCancelled = new MessageResult("SuccessResult.COLLECTIONCANCELLED", @"Collection {collect_number} is canceled.");
        public static readonly MessageResult MappingRecoredSaved = new MessageResult("SuccessResult.MappingRecordSaved.SAVED", "MappingRecord Saved Successfully");

        public static readonly MessageResult StockSynchronized = new MessageResult("SuccessResult.StockSynchrinized", "Syncing {count} products will take approximately {time} minutes.");

    }

}
