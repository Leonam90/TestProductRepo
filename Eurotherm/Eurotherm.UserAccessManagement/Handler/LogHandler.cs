using Eurotherm.SecMan.Data.Migrations;
using MediatR;
using Serilog;

namespace Eurotherm.UserAccessManagement.Handler
{
    public class InfoLogCommand : IRequest<Unit>
    {
        public string Message { get; set; }
        public object[]? Properties { get; set; }
    }

    public class ErrorLogCommand : IRequest<Unit>
    {
        public string Message { get; set; } = string.Empty;
        public Exception? Exception { get; set; }

    }

    /// <summary>
    /// InfoLogCommandHandler
    /// </summary>
    public class InfoLogCommandHandler : IRequestHandler<InfoLogCommand, Unit>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task<Unit> Handle(InfoLogCommand request, CancellationToken cancellationToken)
        {

            if (request.Properties != null && request.Properties.Length > 0)
            {
                Log.Debug(request.Message, request.Properties);
            }
            else
            {
                Log.Debug(request.Message);
            }
            return Task.FromResult(Unit.Value); // Return Unit.Value for void commands
        }
    }

    /// <summary>
    /// ErrorLogCommandHandler
    /// </summary>
    public class ErrorLogCommandHandler : IRequestHandler<ErrorLogCommand, Unit>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task<Unit> Handle(ErrorLogCommand request, CancellationToken cancellationToken)
        {
            Log.Error(request.Exception, request.Message);
            return Task.FromResult(Unit.Value);
        }
    }
}
