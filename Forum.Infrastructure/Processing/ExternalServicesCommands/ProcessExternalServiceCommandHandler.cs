using Dapper;
using Forum.Application.Configuration.Commands;
using Forum.Application.Configuration.Data;
using Forum.Application.Configuration.DomainEvents;
using MediatR;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Forum.Infrastructure.Processing.ExternalServicesCommands
{
    public class ProcessExternalServiceCommandHandler : IRequestHandler<ProcessExternalServiceCommand, Unit>
    {
        private readonly IMediator _mediator;
        private readonly ISqlConnectionFactory _sqlConnectionFactory;

        public ProcessExternalServiceCommandHandler(
            IMediator mediator,
            ISqlConnectionFactory sqlConnectionFactory
            )
        {
            _mediator = mediator;
            _sqlConnectionFactory = sqlConnectionFactory;
        }

        public async Task<Unit> Handle(ProcessExternalServiceCommand command, CancellationToken cancellationToken)
        {
            const string getMessageDataSql = "Select "
                             + "[ExternalServiceMessage].[Id], "
                             + "[ExternalServiceMessage].[Type], "
                             + "[ExternalServiceMessage].[Data] "
                             + "From [app].[ExternalServiceMessages] as [ExternalServiceMessage] "
                             + "Where [ExternalServiceMessage].[ProccessedDate] is null";

            const string updateProcessDateSql = "Update [app].[ExternalServiceMessages] "
                                              + "Set [ProccessedDate] = @Date "
                                              + "Where [Id] = @Id";

            var connection = _sqlConnectionFactory.GetOpenConnection();

            var messagesForExternalServices = await connection.QueryAsync<ExternalServicesMessageDto>(getMessageDataSql);

            var ExternalServicesMessageList = messagesForExternalServices.AsList();

            if(ExternalServicesMessageList.Count > 0)
            {
                foreach(var message in ExternalServicesMessageList)
                {
                    Type type = Assemblies.Application.GetType(message.Type);
                    var request = JsonConvert.DeserializeObject(message.Data, type) as IDomainEventNotification;

                    await this._mediator.Publish(request, cancellationToken);
                    await connection.ExecuteAsync(updateProcessDateSql, new
                    {
                        Date = DateTime.Now,
                        Id = message.Id
                    });
                }
            }

            return Unit.Value;
        }
    }
}
