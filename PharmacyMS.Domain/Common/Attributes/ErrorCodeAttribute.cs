namespace PharmacyMS.Domain.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ErrorCodeAttribute(int code) : Attribute
    {
        public int Code { get; } = code;
    }
}
