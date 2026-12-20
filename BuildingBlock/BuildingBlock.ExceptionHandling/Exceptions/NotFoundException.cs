
namespace BuildingBlock.ExceptionHandling.Exceptions;

public class NotFoundException(string message = "") : Exception(message) { }