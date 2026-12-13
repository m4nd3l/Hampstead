using System.Runtime.Serialization;

namespace Hampstead.Core.Exceptions;

public class AllArgumentsNullException : SystemException {
        private List<string>? parameters { get; }

        public AllArgumentsNullException(params List<string> parameters) 
                => this.parameters = parameters;
        
        protected AllArgumentsNullException(SerializationInfo info, StreamingContext context, params List<string> parameters) : base(info, context) 
                => this.parameters = parameters;
        
        public AllArgumentsNullException(string? message, params List<string> parameters) : base(message) 
                => this.parameters = parameters;
        
        public AllArgumentsNullException(string? message, Exception? innerException, params List<string> parameters) : base(message, innerException) 
                => this.parameters = parameters;
        
        public override string Message {
                get {
                        string baseMessage = base.Message;
                        if (parameters is not null && parameters.Count > 0) 
                                baseMessage += $"Parameters: {string.Join(',', parameters)}";
                        return baseMessage;
                }
        }

        public static void throwIfNull(params List<(string, object?)> parameters) {
                bool allNull = true;
                if (parameters.Count > 0) parameters.ForEach(parameter => allNull = allNull && parameter.Item2 is null);
                if (!allNull) return;
                throw new AllArgumentsNullException([.. parameters.Select(parameter => parameter.Item1)]);
        }
}
