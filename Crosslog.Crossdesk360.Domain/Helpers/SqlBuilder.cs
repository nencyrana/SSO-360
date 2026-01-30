using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace Crosslog.Crossdesk360.Domain.Helpers
{
    public enum JoinType
    {
        Inner,
        Left,
        Right
    }
    public class SqlBuilder
    {
        private string _fromTable;
        private readonly List<string> _joins = new();
        private readonly List<string> _selects = new();
        private readonly List<string> _wheres = new();
        private readonly List<string> _havings = new();
        private bool _isDistinct = false;
        private string _orderBy = string.Empty;
        private string _groupBy = string.Empty;
        private int? _limit = null;
        private int _paramIndex = 0;
        private readonly Dictionary<string, object> _parameters = new();

        public static SqlBuilder From<T>()
        {
            var builder = new SqlBuilder();
            builder._fromTable = typeof(T).Name;
            return builder;
        }

        public static SqlBuilder FromRaw(string fromTable)
        {
            var builder = new SqlBuilder();
            builder._fromTable = fromTable;
            return builder;
        }


        public SqlBuilder Distinct()
        {
            _isDistinct = true;
            return this;
        }

        public SqlBuilder OrderBy(string orderBy)
        {
            _orderBy = orderBy;
            return this;
        }

        public SqlBuilder GroupBy(string groupBy)
        {
            _groupBy = groupBy;
            return this;
        }

        public SqlBuilder Limit(int limit)
        {
            _limit = limit;
            return this;
        }

        public SqlBuilder Join<TLeft, TRight>(JoinType joinType, Expression<Func<TLeft, TRight, bool>> on)
        {
            string joinTypeStr = joinType switch
            {
                JoinType.Left => "LEFT JOIN",
                JoinType.Inner => "INNER JOIN",
                JoinType.Right => "RIGHT JOIN",
                _ => "JOIN"
            };

            var joinTable = typeof(TRight).Name;
            var converter = new ExpressionToSqlConverter(_paramIndex);
            var onClause = converter.Convert(on.Body);

            _paramIndex = converter.ParamIndex;


            // Add any parameters from the join condition
            foreach (var kvp in converter.Parameters)
            {
                _parameters[kvp.Key] = kvp.Value;
            }

            _joins.Add($"{joinTypeStr} `{joinTable}`  ON {onClause}");
            return this;
        }

        public SqlBuilder JoinRaw(string rawJoin)
        {
            _joins.Add(rawJoin);
            return this;
        }

        public SqlBuilder WhereRaw(string whereRaw)
        {
            _wheres.Add(whereRaw);
            return this;
        }
        public SqlBuilder HavingRaw(string havingRaw)
        {
            _havings.Add(havingRaw);
            return this;
        }

        public SqlBuilder Where<T>(Expression<Func<T, bool>> predicate)
        {
            var converter = new ExpressionToSqlConverter(_paramIndex);
            var sql = converter.Convert(predicate.Body);
            _paramIndex = converter.ParamIndex;

            foreach (var kvp in converter.Parameters)
            {
                _parameters[kvp.Key] = kvp.Value;
            }

            _wheres.Add(sql);
            return this;
        }


        public SqlBuilder SelectRaw(string raw)
        {
            _selects.Add(raw);
            return this;
        }

        public string GetParamSql()
        {
            StringBuilder sb = new();

            foreach (var param in _parameters)
            {
                sb.Append($"set {param.Key} = '{param.Value}';");
            }

            return sb.ToString();
        }

        public string ToSql()
        {
            var sql = new StringBuilder();
            sql.Append("SELECT ");
            if (_isDistinct)
                sql.Append("DISTINCT ");

            if (_selects.Any())
                sql.AppendLine(string.Join(", ", _selects));
            else
                sql.AppendLine("*");

            sql.AppendLine($"FROM `{_fromTable}`");

            foreach (var join in _joins)
                sql.AppendLine(join);

            if (_wheres.Any())
            {
                sql.AppendLine("WHERE");
                sql.AppendLine("  " + string.Join(" AND ", _wheres));
            }

            if (!string.IsNullOrWhiteSpace(_groupBy))
                sql.AppendLine($"GROUP BY {_groupBy}");

            if (_havings.Any())
            {
                sql.AppendLine("HAVING");
                sql.AppendLine("  " + string.Join(" AND ", _havings));
            }

            if (!string.IsNullOrWhiteSpace(_orderBy))
                sql.AppendLine($"ORDER BY {_orderBy}");

            if (_limit.HasValue)
                sql.AppendLine($"LIMIT {_limit.Value}");

            return sql.ToString();
        }

        public string AddParameter(string paramName, object value)
        {
            _parameters[paramName] = value;
            return paramName;
        }


        public MySqlParameter[] GetMySqlParams()
        {
            List<MySqlParameter> _mySqlParameters = [];

            foreach (var pair in _parameters)
            {
                _mySqlParameters.Add(new MySqlParameter(pair.Key, pair.Value));
            }

            return _mySqlParameters.ToArray();
        }

        public SqlParameter[] GetMsSqlParams() => GetDbParams<SqlParameter>();

        private T[] GetDbParams<T>() where T : class
        {
            var parameters = new List<T>();

            foreach (var pair in _parameters)
            {
                var param = (T)Activator.CreateInstance(typeof(T), pair.Key, pair.Value ?? DBNull.Value)!;
                parameters.Add(param);
            }

            return parameters.ToArray();
        }

        public IReadOnlyDictionary<string, object> GetParameters() => _parameters;


        public SqlBuilder SelectField<T>(Expression<Func<T, object>> fieldSelector, string alias = null)
        {
            var memberExpr = fieldSelector.Body as MemberExpression
                ?? (fieldSelector.Body as UnaryExpression)?.Operand as MemberExpression;

            if (memberExpr == null)
            {
                throw new ArgumentException("Field selector must reference a property or field.");
            }

            var tableName = typeof(T).Name;
            var columnName = memberExpr.Member.Name;
            var selectClause = $"`{tableName}`.`{columnName}`";

            if (!string.IsNullOrEmpty(alias) && alias != columnName)
            {
                selectClause += $" AS `{alias}`";
            }

            _selects.Add(selectClause);
            return this;
        }
    }

    public class ExpressionToSqlConverter
    {
        private int _paramIndex = 0;
        private readonly Dictionary<string, object> _parameters = new();

        public Dictionary<string, object> Parameters => _parameters;
        public int ParamIndex => _paramIndex;

        public ExpressionToSqlConverter(int parameterIndex)
        {
            _paramIndex = parameterIndex;
        }

        public string Convert(Expression expr)
        {
            return expr switch
            {
                // Handle negated Contains (NOT IN) first
                UnaryExpression ue when ue.NodeType == ExpressionType.Not &&
                                       ue.Operand is MethodCallExpression mc &&
                                       mc.Method.Name == "Contains" =>
                    ConvertContains(mc, negated: true),

                // Regular expressions
                BinaryExpression be =>
                    $"{Convert(be.Left)} {be.NodeType.ToSqlOperator()} {Convert(be.Right)}",

                MemberExpression me =>
                    ConvertMember(me),

                ConstantExpression ce =>
                    ConvertConstant(ce),

                MethodCallExpression mc when mc.Method.Name == "Contains" =>
                    ConvertContains(mc, negated: false),

                MethodCallExpression mc =>
                    ConvertMethodCall(mc),

                UnaryExpression ue =>
                    Convert(ue.Operand),

                _ => throw new NotSupportedException($"Unsupported expression: {expr}")
            };
        }

        private string ConvertContains(MethodCallExpression containsExpr, bool negated)
        {
            if (containsExpr.Arguments.Count != 2 || containsExpr.Object != null)
            {
                throw new NotSupportedException("Contains expression must be in form: array.Contains(item)");
            }

            var column = Convert(containsExpr.Arguments[1]);
            var values = GetEnumerableValues(containsExpr.Arguments[0]);

            if (values.Count == 0)
            {
                return negated ? "1=1" : "1=0"; // NOT IN empty = true, IN empty = false
            }

            var paramNames = values.Select(AddParameter).ToList();
            return $"{column} {(negated ? "NOT " : "")}IN ({string.Join(", ", paramNames)})";
        }

        private List<object> GetEnumerableValues(Expression expr)
        {
            var values = new List<object>();

            if (expr is NewArrayExpression newArrayExpr)
            {
                values.AddRange(newArrayExpr.Expressions
                    .OfType<ConstantExpression>()
                    .Select(ce => ce.Value));
            }
            else if (expr is ConstantExpression constExpr && constExpr.Value is IEnumerable enumerable)
            {
                values.AddRange(enumerable.Cast<object>());
            }
            else
            {
                throw new NotSupportedException("Only constant array/list values are supported in Contains");
            }

            return values;
        }

        private string ConvertMember(MemberExpression me)
        {
            // Handle closure constants (like the 255 values)
            if (TryGetClosureValue(me, out object value))
            {
                return AddParameter(value);
            }

            // Standard member access (table.column)
            if (me.Expression is ParameterExpression pe)
            {
                return $"`{pe.Type.Name}`.{me.Member.Name}";
            }

            // Handle nested member access if needed
            throw new NotSupportedException($"Complex member access not supported: {me}");
        }

        private bool TryGetClosureValue(MemberExpression me, out object value)
        {
            value = null;

            // Handle closure constants (like x => x.CustomerId == 255)
            if (me.Expression is ConstantExpression ce)
            {
                var container = ce.Value;
                var fieldInfo = me.Member as FieldInfo;
                if (fieldInfo != null)
                {
                    value = fieldInfo.GetValue(container);
                    return true;
                }
            }

            // Handle nested members in closures
            if (me.Expression is MemberExpression innerMe)
            {
                if (TryGetClosureValue(innerMe, out var innerValue))
                {
                    var fieldInfo = me.Member as FieldInfo;
                    if (fieldInfo != null)
                    {
                        value = fieldInfo.GetValue(innerValue);
                        return true;
                    }
                }
            }

            return false;
        }

        private string ConvertConstant(ConstantExpression ce)
        {
            // Parameterize all constants except null
            if (ce.Value == null)
            {
                return "NULL";
            }
            return AddParameter(ce.Value);
        }

        private object GetValue(Expression expr)
        {
            // Compile the expression into a delegate and invoke it
            var objectMember = Expression.Convert(expr, typeof(object));
            var getterLambda = Expression.Lambda<Func<object>>(objectMember);
            var getter = getterLambda.Compile();
            return getter();
        }

        private static string FormatConstant(object value)
        {
            return value switch
            {
                string s => $"'{s.Replace("'", "''")}'",
                Guid g => $"'{g}'",
                DateTime dt => $"'{dt:yyyy-MM-dd HH:mm:ss}'",
                bool b => b ? "1" : "0",
                null => "NULL",
                _ => value.ToString()
            };
        }

        private string ConvertMethodCall(MethodCallExpression expr)
        {

            if (expr.Method.Name == "StartsWith" && expr.Object != null && expr.Arguments.Count == 1)
            {
                var column = Convert(expr.Object);
                var arg = Convert(expr.Arguments[0]);
                return $"{column} LIKE CONCAT(CAST({arg} AS CHAR), '%')";
            }

            // Handle string.EndsWith("suffix")
            if (expr.Method.Name == "EndsWith" && expr.Object != null && expr.Arguments.Count == 1)
            {
                var column = Convert(expr.Object);
                var arg = Convert(expr.Arguments[0]);
                return $"{column} LIKE CONCAT('%' , CAST({arg} AS CHAR))";
            }

            // Handle negated Contains (NOT IN)
            if (expr is { Method.Name: "Contains", Object: null } && expr.Arguments[0] is UnaryExpression { Operand: ConstantExpression } unary)
            {
                var values = GetEnumerableValues(unary);
                var column = Convert(expr.Arguments[1]);
                var paramNames = values.Select(AddParameter).ToList();
                return $"{column} NOT IN ({string.Join(", ", paramNames)})";
            }

            // string.Contains pattern — e.g., x.Name.Contains("abc")
            if (expr.Method.Name == "Contains" && expr.Object != null)
            {
                var column = Convert(expr.Object);
                if (expr.Arguments[0] is ConstantExpression ce)
                {
                    var paramName = AddParameter($"%{ce.Value}%");
                    return $"{column} LIKE {paramName}";
                }
                throw new NotSupportedException("Only constant values supported in string.Contains.");
            }

            // Enumerable.Contains pattern — e.g., new[] {1,2,3}.Contains(x.Id)
            if (expr.Method.Name == "Contains" && expr.Object == null && expr.Arguments.Count == 2)
            {
                var column = Convert(expr.Arguments[1]);
                var values = GetEnumerableValues(expr.Arguments[0]);
                var paramNames = values.Select(AddParameter).ToList();
                return $"{column} IN ({string.Join(", ", paramNames)})";
            }

            throw new NotSupportedException($"Unsupported method call: {expr.Method.Name}");
        }

        //private List<object> GetEnumerableValues(Expression expr)
        //{
        //    var values = new List<object>();

        //    if (expr is NewArrayExpression newArrayExpr)
        //    {
        //        foreach (var itemExpr in newArrayExpr.Expressions)
        //        {
        //            if (itemExpr is ConstantExpression ce)
        //            {
        //                values.Add(ce.Value);
        //            }
        //            else
        //            {
        //                throw new NotSupportedException("Only constant values are supported in array Contains.");
        //            }
        //        }
        //    }
        //    else if (expr is ConstantExpression constExpr &&
        //             constExpr.Value is System.Collections.IEnumerable enumerable)
        //    {
        //        foreach (var item in enumerable)
        //        {
        //            values.Add(item);
        //        }
        //    }
        //    else
        //    {
        //        throw new NotSupportedException("Unsupported collection type in Contains.");
        //    }

        //    return values;
        //}

        //private string ConvertMethodCall(MethodCallExpression expr)
        //{
        //    // string.Contains pattern — e.g., x.Name.Contains("abc")
        //    if (expr.Method.Name == "Contains" && expr.Object != null)
        //    {
        //        var column = Convert(expr.Object);
        //        if (expr.Arguments[0] is ConstantExpression ce)
        //        {
        //            var paramName = AddParameter($"%{ce.Value}%");
        //            return $"{column} LIKE {paramName}";
        //        }

        //        throw new NotSupportedException("Only constant values supported in string.Contains.");
        //    }

        //    // Enumerable.Contains pattern — e.g., new[] {1,2,3}.Contains(x.Id)
        //    if (expr.Method.Name == "Contains" && expr.Object == null && expr.Arguments.Count == 2)
        //    {
        //        var column = Convert(expr.Arguments[1]);
        //        var values = new List<object>();

        //        // Handle new[] {1, 2, 3}
        //        if (expr.Arguments[0] is NewArrayExpression newArrayExpr)
        //        {
        //            foreach (var itemExpr in newArrayExpr.Expressions)
        //            {
        //                if (itemExpr is ConstantExpression ce)
        //                {
        //                    values.Add(ce.Value);
        //                }
        //                else
        //                {
        //                    throw new NotSupportedException("Only constant values are supported in array Contains.");
        //                }
        //            }
        //        }
        //        // Handle variable or constant list like var list = new List<int> { 1, 2, 3 }
        //        else if (expr.Arguments[0] is ConstantExpression constExpr &&
        //                 constExpr.Value is System.Collections.IEnumerable enumerable)
        //        {
        //            foreach (var item in enumerable)
        //            {
        //                values.Add(item);
        //            }
        //        }
        //        else
        //        {
        //            throw new NotSupportedException("Unsupported collection type in Contains.");
        //        }

        //        var paramNames = values.Select(AddParameter).ToList();
        //        return $"{column} IN ({string.Join(", ", paramNames)})";
        //    }

        //    throw new NotSupportedException($"Unsupported method call: {expr.Method.Name}");
        //}


        //private string ConvertConstant(ConstantExpression ce)
        //{
        //    return AddParameter(ce.Value);
        //}

        private string AddParameter(object value)
        {
            string paramName = $"@p{_paramIndex++}";
            _parameters[paramName] = value;
            return paramName;
        }
    }

    public static class ExpressionTypeExtensions
    {
        public static string ToSqlOperator(this ExpressionType type) => type switch
        {
            ExpressionType.Equal => "=",
            ExpressionType.NotEqual => "<>",
            ExpressionType.AndAlso => "AND",
            ExpressionType.OrElse => "OR",
            ExpressionType.GreaterThan => ">",
            ExpressionType.GreaterThanOrEqual => ">=",
            ExpressionType.LessThan => "<",
            ExpressionType.LessThanOrEqual => "<=",
            _ => throw new NotSupportedException($"Unsupported operator: {type}")
        };
    }
}

