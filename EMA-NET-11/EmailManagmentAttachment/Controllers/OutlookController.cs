using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MimeKit;

namespace EmailManagmentAttachment.Controllers
{
    public class OutlookController
    {
        private readonly string _pathinit = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments, Environment.SpecialFolderOption.Create),
            "emailmanagmentattachment", "iblanquelhotmailcom", "tmp");

        private readonly IAttach attach;

        public OutlookController(IAttach _attach)
        {
            this.attach = _attach;
        }

        public void Read()
        {
            using (var client = new ImapClient())
            {
                // For demo-purposes, accept all SSL certificates.
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                // TODO: configurar el servidor y las credenciales reales antes de ejecutar.
                // client.Connect("imap-mail.outlook.com", 993, true);
                // client.Authenticate("usuario@outlook.com", "********");

                // The Inbox folder is always available on all IMAP servers...
                FolderAccess readOnly = FolderAccess.ReadOnly;
                var inbox = client.Inbox;
                inbox.Open(readOnly);

                DateTime dateTime = new DateTime(1994, 1, 1);

                var personal = client.GetFolder(client.PersonalNamespaces[0]);

                foreach (var item in personal.GetSubfolders(StatusItems.None, false))
                {
                    ListUid(item);
                }

                // MailKit mapea "SENTSINCE" a DeliveredAfter (SentAfter no existe en la API).
                IList<UniqueId> uids = client.Inbox.Search(SearchQuery.DeliveredAfter(dateTime));

                foreach (UniqueId item in uids)
                {
                    MimeMessage message = client.Inbox.GetMessage(item);
                    Console.WriteLine("Subject: {0}", message.Subject);
                }

                client.Disconnect(true);
                Console.Read();
            }
        }

        private IList<UniqueId> ListUid(IMailFolder mailFolder)
        {
            mailFolder.Open(FolderAccess.ReadOnly);
            IList<UniqueId> list = mailFolder.Search(SearchQuery.All);
            Console.WriteLine("Folder{0} ", mailFolder.Name);

            foreach (UniqueId item2 in list)
            {
                try
                {
                    MimeMessage message = mailFolder.GetMessage(item2);

                    foreach (var attachment in message.Attachments)
                    {
                        string fileName;
                        string source;

                        if (attachment is MessagePart rfc822)
                        {
                            fileName = attachment.ContentDisposition?.FileName ?? attachment.ContentType.Name;
                            rfc822.Message.WriteTo(Path.Combine(this._pathinit, fileName));
                            source = Path.Combine(this._pathinit, fileName);
                        }
                        else
                        {
                            var part = (MimePart)attachment;
                            fileName = part.FileName;
                            source = Path.Combine(this._pathinit, fileName);
                            using (var stream = File.Create(source))
                            {
                                part.Content.DecodeTo(stream);
                            }
                        }

                        attach.file = fileName;
                        attach.source = source;
                        attach.CheckPath();
                        attach.Move();
                    }

                    var getChilds = mailFolder.GetSubfolders(StatusItems.None, false);
                    if (getChilds.Count() > 0)
                    {
                        foreach (var item in getChilds)
                        {
                            if (item.Name == ".before attachs" || item.Name == ".before heart")
                                continue;

                            this.ListUid(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            return list;
        }
    }
}