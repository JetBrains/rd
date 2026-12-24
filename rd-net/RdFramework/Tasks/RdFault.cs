using System;
using System.Runtime.Serialization;
using JetBrains.Annotations;
using JetBrains.Diagnostics;
using JetBrains.Serialization;
#if !NET10_0_OR_GREATER
using System.Security.Permissions;
#endif

namespace JetBrains.Rd.Tasks
{
  [PublicAPI]
  [Serializable]
  public class RdFault : Exception
  {
    public string? ReasonTypeFqn { get; private set; }
    public string? ReasonText { get; private set; }
    public string? ReasonMessage { get; private set; }

    public RdFault(Exception inner) : base(inner.Message, inner)
    {
      ReasonTypeFqn = inner.GetType().FullName;
      ReasonMessage = inner.Message;
      try
      {
        ReasonText = inner.ToString(); //todo Use system capabilities, stack traces, etc
      }
      catch (Exception e)
      {
        ReasonText = $"An error occurred while attempting to render the full exception: {e.Message}";
      }
    }

#if !NET10_0_OR_GREATER
    [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
#else
    [Obsolete]
#endif
    protected RdFault(SerializationInfo info, StreamingContext context) : base(info, context)
    {
      ReasonTypeFqn = info.GetString(nameof(ReasonTypeFqn));
      ReasonText = info.GetString(nameof(ReasonText));
      ReasonMessage = info.GetString(nameof(ReasonMessage));
    }

#if !NET10_0_OR_GREATER
    [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
#else
    [Obsolete]
#endif
    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
      info.AddValue(nameof(ReasonTypeFqn), ReasonTypeFqn);
      info.AddValue(nameof(ReasonText), ReasonText);
      info.AddValue(nameof(ReasonMessage), ReasonMessage);

      base.GetObjectData(info, context);
    }

    public RdFault(string reasonTypeFqn, string reasonMessage, string reasonText, Exception? reason = null)
      : base(reasonMessage + (reason == null ? ", reason: " + reasonText : ""), reason)
    {
      ReasonTypeFqn = reasonTypeFqn;
      ReasonMessage = reasonMessage;
      ReasonText = reasonText;
    }

    public static RdFault Read(SerializationCtx ctx, UnsafeReader reader)
    {
      var typeFqn = reader.ReadString().NotNull("typeFqn");
      var message = reader.ReadString().NotNull("message");
      var body = reader.ReadString().NotNull("body");

      return new RdFault(typeFqn, message, body);
    }

    public static void Write(SerializationCtx ctx, UnsafeWriter writer, RdFault value)
    {
      writer.WriteString(value.ReasonTypeFqn);
      writer.WriteString(value.ReasonMessage);
      writer.WriteString(value.ReasonText);
    }
  }
}