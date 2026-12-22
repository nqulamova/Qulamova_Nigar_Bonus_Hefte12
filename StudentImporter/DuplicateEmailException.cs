using System;

public class DuplicateEmailException : Exception
{
    public DuplicateEmailException(string email)
        : base("Email already exists: " + email)
    {
    }
}