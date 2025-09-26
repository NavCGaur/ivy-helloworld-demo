using Ivy;

namespace IvyHelloWorld.Apps;

[App(icon:Icons.PartyPopper, title:"Hello Ivy")]
public class HelloApp : ViewBase
{
    public override object? Build()
    {
        return Layout.Center()
               | (new Card(
                   Layout.Vertical().Gap(6).Padding(2)
                   | Text.H2("Hello Ivy")
                   | Text.Block("Hello, world! This is my first Ivy app.")
                 )
                 .Width(Size.Units(120).Max(500)));
    }
}