namespace PharmacyMS.Domain.Common.Results
{
    public class ServiceOperationResult
    {
        public bool IsSuccess => Errors.Count == 0;

        public List<Error> Errors { get; } = [];

        public void AddError(Error error) => Errors.Add(error);
        public void AddErrors(IEnumerable<Error> errors) => Errors.AddRange(errors);
    }

    public class ServiceOperationResult<TEntity> : ServiceOperationResult
    {
        public TEntity? Result { get; set; }
    }
}