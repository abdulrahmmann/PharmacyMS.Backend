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

    public class BulkServiceOperationResult : ServiceOperationResult
    {
        public int Requested { get; set; }
        public int Succeeded => SucceededIds.Count;
        public List<int> SucceededIds { get; } = [];
        public List<BulkOperationFailure> Failed { get; } = [];

        public void AddSucceeded(IEnumerable<int> ids) => SucceededIds.AddRange(ids);
        public void AddFailure(int id, Error error) => Failed.Add(new BulkOperationFailure(id, error.Code, error.Message));
    }

    public readonly record struct BulkOperationFailure(int Id, string Code, string Message);
}