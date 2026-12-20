namespace BuildingBlock.ExceptionHandling.Exceptions;

public class AuthenticationException(string message = "") : Exception(message) { }