using QueryMutilator.Core.Randomness;
using System;
using System.Collections.Generic;
using System.Text;

namespace QueryMutilator.Core.SQL
{
    public class TSqlTextGenerator : SyntheticTextGenerator
    {
        #region Constructors

        public TSqlTextGenerator(int? seed) : base(seed) { }

        public TSqlTextGenerator(IRandomProvider randomProvider) : base(randomProvider) { }

        #endregion

        public string MaybeStatementTerminator(SqlStatementTerminatorOptions terminatorDetails)
        {
            ArgumentNullException.ThrowIfNull(terminatorDetails);

            return this.Maybe(terminatorDetails.Probability) ? this.GenerateStatementTerminator(terminatorDetails) : string.Empty;
        }

        public string MaybeSetStatement(TSqlTogglableSetOptions setOption, bool enable, int odds)
        {
            return this.Maybe(odds) ? this.GenerateSetStatement(setOption, enable) : string.Empty;
        }

        public string GenerateNOP()
        {
            throw new NotImplementedException();
        }

        public string GenerateStatementTerminator(SqlStatementTerminatorOptions terminatorDetails)
        {
            ArgumentNullException.ThrowIfNull(terminatorDetails);

            StringBuilder result = new();

            result.Append(';');

            if (terminatorDetails.IncludeGoStatement)
            {
                result.Append(terminatorDetails.WhitespacePreceedingGoStatement);
                result.Append($"{Environment.NewLine}GO");
            }

            return result.ToString();
        }

        public string GenerateSetStatement(TSqlTogglableSetOptions setOption, bool enable)
        {
            string optionValue = enable ? "ON" : "OFF";
            return $"SET {setOption} {optionValue};";
        }

        public string GenerateRandomIdentifier(int length)
        {
            if (length <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Length must be greater than zero.");
            }

            throw new NotImplementedException();
        }

        public string GenerateSetOptionsXml()
        {
            string rootElementName = this.RandomProvider.Choose<string>("sets", "opts", "state", "current", "requested", "desired");
            string itemElementName = this.RandomProvider.Choose<string>("item", "thing", "entity", "ent", "data", "set");

            StringBuilder stringBuilder = new();

            stringBuilder.Append($"<{rootElementName}>");

            if (this.Maybe())
            {
                Dictionary<string, string> setOptions = [];
                setOptions.Add("STATISTICS IO", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("STATISTICS TIME", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("DATEFIRST", this.RandomProvider.GetNumber(1, 7).ToString());
                setOptions.Add("DATEFORMAT", this.RandomProvider.Choose<string>("mdy", "dmy", "ymd", "ydm", "myd", "dym"));
                setOptions.Add("DEADLOCK_PRIORITY", this.RandomProvider.GetNumber(-10, 10).ToString());
                setOptions.Add("LOCK_TIMEOUT", this.RandomProvider.GetNumber(-1, 1800).ToString());
                setOptions.Add("CONCAT_NULL_YIELDS_NULL", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("CURSOR_CLOSE_ON_COMMIT", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("FIPS_FLAGGER", this.RandomProvider.Choose<string>("ENTRY", "FULL", "INTERMEDIATE", "OFF"));
                setOptions.Add("IDENTITY_INSERT", this.Maybe() ? "ON" : "OFF"); // This would be invalid syntax, needs table name
                setOptions.Add("LANGUAGE ", "us_english");
                setOptions.Add("QUOTED_IDENTIFIER", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("ARITHABORT", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("ARITHIGNORE", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("NOCOUNT", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("NOEXEC", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("NUMERIC_ROUNDABORT", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("PARSEONLY", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("QUERY_GOVERNOR_COST_LIMIT", this.RandomProvider.GetNumber(0, 100).ToString());
                setOptions.Add("RESULT_SET_CACHING", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("ROWCOUNT", this.RandomProvider.GetNumber(0, int.MaxValue).ToString());
                setOptions.Add("TEXTSIZE", this.RandomProvider.GetNumber(0, int.MaxValue).ToString());
                setOptions.Add("ANSI_DEFAULTS", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("ANSI_NULL_DFLT_OFF", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("ANSI_NULL_DFLT_ON", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("ANSI_NULLS", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("ANSI_PADDING", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("ANSI_WARNINGS", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("FORCEPLAN", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("SHOWPLAN_ALL", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("SHOWPLAN_TEXT", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("SHOWPLAN_XML", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("STATISTICS XML", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("STATISTICS PROFILE", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("IMPLICIT_TRANSACTIONS", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("REMOTE_PROC_TRANSACTIONS", this.Maybe() ? "ON" : "OFF");
                setOptions.Add("TRANSACTION ISOLATION LEVEL", this.RandomProvider.Choose<string>("READ UNCOMMITTED", "READ COMMITTED", "REPEATABLE READ", "SNAPSHOT", "SERIALIZABLE"));
                setOptions.Add("XACT_ABORT", this.Maybe() ? "ON" : "OFF");

                foreach (var option in setOptions)
                {
                    if (this.Maybe(0.33333D))
                    {
                        // Omit this one
                        continue;
                    }

                    if (this.Maybe())
                    {
                        stringBuilder.Append(this.MaybeWhitespace());
                        stringBuilder.Append($"<{itemElementName} name='{option.Key}' value='{option.Value}' />");
                        stringBuilder.Append(this.MaybeNewline());
                    }
                    else if (this.Maybe())
                    {
                        stringBuilder.Append(this.MaybeWhitespace());
                        stringBuilder.Append($"<{itemElementName} name='{option.Key}' value='{option.Value}'>");
                        stringBuilder.Append(this.MaybeWhitespace());
                        stringBuilder.Append($"</{itemElementName}>");
                        stringBuilder.Append(this.MaybeNewline());
                    }
                    else if (this.Maybe())
                    {
                        stringBuilder.Append(this.MaybeWhitespace());
                        stringBuilder.Append($"<{itemElementName}>");
                        stringBuilder.Append(this.MaybeWhitespace());
                        stringBuilder.Append(this.MaybeNewline());
                        stringBuilder.Append($"<name>{option.Key}</name><value>{option.Value}</value>");
                        stringBuilder.Append(this.MaybeWhitespace());
                        stringBuilder.Append(this.MaybeNewline());
                        stringBuilder.Append($"</{itemElementName}>");
                        stringBuilder.Append(this.MaybeNewline());
                    }

                    if (this.Maybe(0.1D))
                    {
                        if (this.Maybe())
                        {
                            stringBuilder.Append(this.MaybeWhitespace());
                            stringBuilder.Append($"<{itemElementName} />");
                            stringBuilder.Append(this.MaybeWhitespace());
                            stringBuilder.Append(this.MaybeNewline());
                        }
                        else
                        {
                            stringBuilder.Append(this.MaybeWhitespace());
                            stringBuilder.Append($"<{itemElementName}>");
                            stringBuilder.Append(this.MaybeWhitespace());
                            stringBuilder.Append(this.MaybeNewline());
                            stringBuilder.Append($"</{itemElementName}>");
                            stringBuilder.Append(this.MaybeWhitespace());
                            stringBuilder.Append(this.MaybeNewline());
                        }
                    }
                }
            }

            stringBuilder.Append($"</{rootElementName}>");

            return stringBuilder.ToString();
        }
    }
}
