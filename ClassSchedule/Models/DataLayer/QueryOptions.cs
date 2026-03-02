using System;
using System.Linq.Expressions;


namespace ClassSchedule.Models.DataLayer
{
    public class QueryOptions<T>
    {
        // public properties for sorting and filtering
        public Expression<Func<T, Object>> OrderBy { get; set; }
        public Expression<Func<T, Object>> ThenOrderBy { get; set; }
        public Expression<Func<T, bool>> Where { get; set; }

        // private string array for include statements
        private string[] includes;
        public string Includes
        {
            set => includes = value.Replace(" ", "").Split(',');
        }
        public string[] GetIncludes() => includes ?? Array.Empty<string>();

        public bool HasWhere => Where != null;
        public bool HasOrderBy => OrderBy != null;
        public bool HasThenOrderBy => ThenOrderBy != null;
        public bool HasIncludes => includes != null && includes.Length > 0;
    }
}