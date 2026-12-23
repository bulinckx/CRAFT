using System.Text;
using System.Text.RegularExpressions;

namespace CRAFT
{
    public enum SearchMode
    {
        Default = 0,
        Simple,
        Regex
    }

    public class StringReplaceStreamReader : TextReader, IDisposable, IAsyncDisposable
    {
        public Stream BaseStream { get; }
        public long Length => this.BaseStream.Length;
        public bool EndOfStream => this.BaseStream.Position == this.BaseStream.Length;

        public SearchMode SearchMode { get; }

        private const int DefaultCapacity = 4096;
        private readonly IDictionary<string, string> stringReplaceTable;
        private readonly StringComparison stringComparison;
        private readonly Encoding encoding;
        private readonly Decoder decoder;
        private readonly MatchEvaluator? matchEvaluator;
        private readonly Regex? regularExpression;
        private readonly byte[] byteBuffer;
        private readonly char[] charBuffer;

        public StringReplaceStreamReader(Stream stream, Encoding encoding, IDictionary<string, string> stringReplaceTable) : this(stream, encoding, stringReplaceTable, StringComparison.OrdinalIgnoreCase, SearchMode.Simple)
        {
        }

        public StringReplaceStreamReader(Stream stream, Encoding encoding, IDictionary<string, string> stringReplaceTable, SearchMode searchMode) : this(stream, encoding, stringReplaceTable, StringComparison.OrdinalIgnoreCase, searchMode)
        {
        }

        public StringReplaceStreamReader(Stream stream, Encoding encoding, IDictionary<string, string> stringReplaceTable, StringComparison stringComparison) : this(stream, encoding, stringReplaceTable, stringComparison, SearchMode.Simple)
        {
        }

        public StringReplaceStreamReader(Stream stream, Encoding encoding, IDictionary<string, string> stringReplaceTable, StringComparison stringComparison, SearchMode searchMode)
        {
            ArgumentNullException.ThrowIfNull(stream, nameof(stream));
            ArgumentNullException.ThrowIfNull(stringReplaceTable, nameof(stringReplaceTable));

            this.BaseStream = stream;
            this.encoding = encoding ?? Encoding.Default;
            this.decoder = this.encoding.GetDecoder();
            this.stringReplaceTable = stringReplaceTable;
            this.stringComparison = stringComparison;
            this.SearchMode = searchMode;
            this.regularExpression = null;
            this.matchEvaluator = ReplaceMatch;

            if (searchMode is SearchMode.Regex)
            {
                RegexOptions regexOptions = CreateDefaultRegexOptions(stringComparison);

                var searchPatternBuilder = new StringBuilder();
                foreach (KeyValuePair<string, string> entry in stringReplaceTable)
                {
                    // Creates the following regular expression:
                    // "\b[search_key]\b|\b[search_key]\b"
                    string pattern = @$"\b{entry.Key}\b";
                    searchPatternBuilder.Append(pattern);
                    searchPatternBuilder.Append('|');
                }

                string searchPattern = searchPatternBuilder.ToString().TrimEnd('|');
                this.regularExpression = new Regex(searchPattern, regexOptions);
            }

            this.byteBuffer = new byte[StringReplaceStreamReader.DefaultCapacity];
            int charBufferSize = this.encoding.GetMaxCharCount(this.byteBuffer.Length);
            this.charBuffer = new char[charBufferSize];
        }

        public StringReplaceStreamReader(Stream stream, Encoding encoding, string searchAndReplacePattern, MatchEvaluator matchEvaluator) : this(stream, encoding, searchAndReplacePattern, matchEvaluator, RegexOptions.None)
        {
        }

        public StringReplaceStreamReader(Stream stream, Encoding encoding, string searchAndReplacePattern, MatchEvaluator matchEvaluator, RegexOptions regexOptions)
        {
            ArgumentNullException.ThrowIfNull(stream, nameof(stream));
            ArgumentNullException.ThrowIfNullOrWhiteSpace(searchAndReplacePattern, nameof(searchAndReplacePattern));
            ArgumentNullException.ThrowIfNull(matchEvaluator, nameof(matchEvaluator));

            this.BaseStream = stream;
            this.encoding = encoding ?? Encoding.Default;
            this.decoder = this.encoding.GetDecoder();
            this.matchEvaluator = matchEvaluator;
            this.SearchMode = SearchMode.Regex;
            this.stringReplaceTable = new Dictionary<string, string>();
            this.stringComparison = StringComparison.OrdinalIgnoreCase;

            if (regexOptions is RegexOptions.None)
            {
                regexOptions = CreateDefaultRegexOptions(stringComparison);
            }
            else if ((regexOptions & RegexOptions.Compiled) == 0)
            {
                regexOptions |= RegexOptions.Compiled;
            }

            this.regularExpression = new Regex(searchAndReplacePattern, regexOptions);
            this.byteBuffer = new byte[StringReplaceStreamReader.DefaultCapacity];
            int charBufferSize = this.encoding.GetMaxCharCount(this.byteBuffer.Length);
            this.charBuffer = new char[charBufferSize];
        }

        public override int Peek()
        {
            int value = Read();
            this.BaseStream.Seek(this.BaseStream.Position - 1, SeekOrigin.Begin);

            return value;
        }

        public override int Read()
          => this.BaseStream.ReadByte();

        public override Task<string> ReadToEndAsync()
          => ReadToEndAsync(CancellationToken.None);

        public override async Task<string> ReadToEndAsync(CancellationToken cancellationToken)
        {
            if (!this.BaseStream.CanRead)
            {
                throw new InvalidOperationException("Source stream is not readable.");
            }

            var textBuilder = new StringBuilder(StringReplaceStreamReader.DefaultCapacity);

            while (!this.EndOfStream)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int bytesRead = await this.BaseStream.ReadAsync(this.byteBuffer, 0, this.byteBuffer.Length);
                bool flush = this.EndOfStream;
                int charsRead = this.decoder.GetChars(this.byteBuffer, 0, bytesRead, this.charBuffer, 0, flush);
                textBuilder.Append(charBuffer, 0, charsRead);
            }

            cancellationToken.ThrowIfCancellationRequested();
            SearchAndReplace(textBuilder, cancellationToken, out string result);

            return result;
        }

        public ValueTask DisposeAsync()
          => ((IAsyncDisposable)this.BaseStream).DisposeAsync();

        private void SearchAndReplace(StringBuilder textBuilder, CancellationToken cancellationToken, out string result)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (this.SearchMode is SearchMode.Simple or SearchMode.Default)
            {
                foreach (KeyValuePair<string, string> entry in this.stringReplaceTable)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    textBuilder.Replace(entry.Key, entry.Value);
                }

                result = textBuilder.ToString();
            }
            else if (this.SearchMode is SearchMode.Regex)
            {
                string input = textBuilder.ToString();
                result = this.regularExpression!.Replace(input, this.matchEvaluator!);
            }
            else
            {
                throw new NotImplementedException($"Search mode {this.SearchMode} is not implemented.");
            }
        }

        private string ReplaceMatch(Match match)
          => this.stringReplaceTable.TryGetValue(match.Value, out string replacement)
            ? replacement
            : match.Value;

        private RegexOptions CreateDefaultRegexOptions(StringComparison stringComparison)
        {
            RegexOptions regexOptions = RegexOptions.Multiline | RegexOptions.Compiled;
            if (stringComparison is StringComparison.CurrentCultureIgnoreCase or StringComparison.InvariantCultureIgnoreCase or StringComparison.OrdinalIgnoreCase)
            {
                regexOptions |= RegexOptions.IgnoreCase;
            }

            return regexOptions;
        }
    }
}