namespace RealTimeCollaborativeApp.Constants;

public static class ApiMessages
{
    // ✅ Generic
    public const string Success = "Request successful.";
    public const string Created = "Resource created successfully.";
    public const string Updated = "Resource updated successfully.";
    public const string Deleted = "Resource deleted successfully.";
    public const string Retrieved = "Retrieved successfully.";
    public const string NoContent = "No content available.";

    // ❌ Errors
    public const string BadRequest = "Invalid request.";
    public const string NotFound = "Resource not found.";
    public const string Unauthorized = "Unauthorized access.";
    public const string Forbidden = "Forbidden request.";
    public const string Conflict = "Resource conflict occurred.";
    public const string ValidationFailed = "Validation failed.";
    public const string UnexpectedError = "An unexpected error occurred.";

    // 👤 User
    public const string UserCreated = "User created successfully.";
    public const string UserUpdated = "User updated successfully.";
    public const string UserDeleted = "User deleted successfully.";
    public const string UserNotFound = "User not found.";
    public const string InvalidCredentials = "Invalid username or password.";

    // 🔑 Authentication
    public const string LoginSuccess = "Login successful.";
    public const string LogoutSuccess = "Logout successful.";
    public const string TokenExpired = "Token has expired.";
    public const string TokenInvalid = "Token is invalid.";

    // 📦 Domain-specific (expand as needed)

    public const string PaymentSuccess = "Payment processed successfully.";
    public const string PaymentFailed = "Payment failed.";
    public const string PaymentPending = "Payment is pending.";

    // 💬 Submissions
    public const string Shared = "Submission shared successfully.";
    public const string ShareFailed = "Failed to share submission.";
}
