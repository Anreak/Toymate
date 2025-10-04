using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Chatmessage
{
    public uint Id { get; set; }

    public uint ConversationId { get; set; }

    public Guid SenderId { get; set; }

    public string Message { get; set; } = null!;

    public DateTime SentAt { get; set; }

    public virtual Chatconversation Conversation { get; set; } = null!;

    public virtual User Sender { get; set; } = null!;
}
