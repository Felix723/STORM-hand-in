using CommunityToolkit.Mvvm.Messaging.Messages;
using Csharp.Models;

namespace Csharp;

public class NavigationMessage : ValueChangedMessage<SidebarItem>
{
    public NavigationMessage(SidebarItem value) : base(value)
    {
    }
}