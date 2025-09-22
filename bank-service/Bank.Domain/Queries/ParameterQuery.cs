using System.Linq.Expressions;

namespace Bank.Domain.Queries
{
    public class ParameterQuery<T>
    {
        public Expression<Func<T, bool>> Where { get; set; }
        public string[] Includes { get; set; }
        public Expression<Func<T, object>> OrderBy { get; set; }
        public bool? OrderAsc { get; set; }
        public int? PageNumber { get; set; }
        public int? RowsOfPage { get; set; }
        public bool? AllRows { get; set; }
    }
}
