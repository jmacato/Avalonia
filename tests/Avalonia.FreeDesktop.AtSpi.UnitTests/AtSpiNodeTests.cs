using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Xunit;

namespace Avalonia.FreeDesktop.AtSpi.UnitTests;

public class AtSpiNodeTests
{
    [Fact]
    public void Accessible_Name_Does_Not_Fall_Back_To_Class_Name()
    {
        var peer = new ButtonAutomationPeer(new Button());

        Assert.Equal("Button", peer.GetClassName());
        Assert.Empty(peer.GetName());
        Assert.Empty(AtSpiNode.GetAccessibleName(peer));
    }

    [Fact]
    public void Accessible_Name_Matches_Automation_Peer_Name()
    {
        var peer = new ButtonAutomationPeer(new Button { Content = "Save" });

        Assert.Equal("Save", peer.GetName());
        Assert.Equal("Save", AtSpiNode.GetAccessibleName(peer));
    }
}
