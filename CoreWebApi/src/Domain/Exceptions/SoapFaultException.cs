namespace CoreWebApi.Domain.Exceptions;

public class SoapFaultException : DomainException
{
    public string? FaultCode { get; }

    public SoapFaultException(string message, string? faultCode = null)
        : base(message)
    {
        FaultCode = faultCode;
    }

    public SoapFaultException(string message, Exception innerException, string? faultCode = null)
        : base(message, innerException)
    {
        FaultCode = faultCode;
    }
}
