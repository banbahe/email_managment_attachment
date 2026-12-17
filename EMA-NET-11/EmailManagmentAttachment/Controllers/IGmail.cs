using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using System;
using System.Collections.Generic;

namespace EmailManagmentAttachment.Controllers
{
    internal interface IGmail
    {
        Message GetMessage(GmailService service, string userId, string messageId);

        bool GetAttachments(GmailService service, string userId, string messageId);

        List<Message> ListMessages(GmailService service, string userId, string query);
    }
}