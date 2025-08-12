using System;
using System.Collections.Generic;

namespace ToyMate.Models;

public partial class Chatmessage
{
    public int Id { get; set; }

    public int ConversationId { get; set; }

    public int SenderId { get; set; }

    public string Message { get; set; } = null!;

    public DateTime SentAt { get; set; }

    public virtual Chatconversation Conversation { get; set; } = null!;

    public virtual User Sender { get; set; } = null!;
}
