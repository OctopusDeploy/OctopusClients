using System.Threading;
using Nancy;
using NUnit.Framework;
using Octopus.Client.Extensibility;
using Octopus.Client.Model;
using Octopus.Client.Repositories.Async;
using Assert = NUnit.Framework.Legacy.ClassicAssert;

namespace Octopus.Client.Tests.Integration.Repository
{
    public class MachineRepositoryTest : HttpIntegrationTestBase
    {
        public MachineRepositoryTest()
            : base(UrlPathPrefixBehaviour.UseNoPrefix) //as the canned responses have no prefix, it falls over if we try and isolate the tests with a different prefix
        {
            Get($"{TestRootPath}api/machines/Machines-1/tasks", parameters =>
            {
                string content = GetCannedResponse(parameters);
                return Response.AsText(content, "application/json");
            });
        }

        [Test]
        public void AsyncGetTasksReturnsAllPages()
        {
            var machine = new MachineResource { Links = new LinkCollection { { "TasksTemplate", $"{TestRootPath}api/machines/Machines-1/tasks{{?skip}}" } } };
            var repository = new MachineRepository(new OctopusAsyncRepository(AsyncClient));
            var tasks = repository.GetTasks(machine, CancellationToken.None).Result;

            Assert.That(tasks.Count, Is.EqualTo(139));
        }

        [Test]
        public void SyncGetTasksReturnsAllPages()
        {
            var machine = new MachineResource { Links = new LinkCollection { { "TasksTemplate", $"{TestRootPath}api/machines/Machines-1/tasks{{?skip}}" } } };
            var repository = new Client.Repositories.MachineRepository(SyncClient.Repository);
            var tasks = repository.GetTasks(machine);

            Assert.That(tasks.Count, Is.EqualTo(139));
        }
    }
}
