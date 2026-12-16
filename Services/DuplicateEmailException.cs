namespace StudentManagement.Services;

// Custom exception thrown by the service when an email is already taken.
// The controller catches it and translates it into HTTP 409 Conflict.
public class DuplicateEmailException : Exception
{
    public DuplicateEmailException(string email)
        : base($"A student with email '{email}' already exists.")
    {
    }
}
