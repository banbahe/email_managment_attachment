using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using EmailManagmentAttachment.Controllers;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;

namespace EmailManagmentAttachment
{
    internal class Program
    {
        private static readonly string[] Scopes = { GmailService.Scope.GmailReadonly };
        private const string ApplicationName = "Gmail.API.NET.Quickstart";

        private static readonly string PathInit = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments, Environment.SpecialFolderOption.Create),
            "emailmanagmentattachment", "config");

        static async Task Main(string[] args)
        {
            IAttach attach = new AttachController();

            var outlookController = new OutlookController(attach);
            outlookController.Read();

            var gmail = new GmailController(attach);

            var clientSecretPath = Path.Combine(PathInit, "client_secret.json");

            UserCredential credential;

            await using (var stream = new FileStream(clientSecretPath, FileMode.Open, FileAccess.Read))
            {
                try
                {
                    string credPath = Path.Combine(PathInit, ".credentials", "gmail-dotnet-quickstart.json");

                    credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                        GoogleClientSecrets.FromStream(stream).Secrets,
                        Scopes,
                        "user",
                        CancellationToken.None,
                        new FileDataStore(credPath, true)).ConfigureAwait(false);

                    Console.WriteLine("Credential file saved to: " + credPath);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(ex);
                    throw;
                }
            }

            // Create Gmail API service.
            var service = new GmailService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName,
            });

            // Read mail: list messages with attachments and save each attachment.
            IList<Message> listMessage = gmail.ListMessages(service, "me", "has:attachment");
            foreach (var item in listMessage)
            {
                var message = gmail.GetMessage(service, "me", item.Id);
                if (message != null)
                {
                    gmail.GetAttachments(service, "me", message.Id);
                }
            }

            Console.ReadLine();
        }
    }
}