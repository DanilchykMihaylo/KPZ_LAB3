using System;
using System.Text;

abstract class LightNode
{
    public abstract string OuterHTML();
    public abstract string InnerHTML();
}

class LightTextNode : LightNode
{
    private string text;

    public LightTextNode(string text)
    {
        this.text = text;
    }

    public override string OuterHTML()
    {
        return text;
    }

    public override string InnerHTML()
    {
        return text;
    }
}

class LightElementNode : LightNode
{
    private string tagName;
    private string displayType;
    private bool isSelfClosing;

    private List<string> classes = new List<string>();
    private List<LightNode> children = new List<LightNode>();

    public LightElementNode(
        string tagName,
        string displayType,
        bool isSelfClosing)
    {
        this.tagName = tagName;
        this.displayType = displayType;
        this.isSelfClosing = isSelfClosing;
    }

    public void AddClass(string className)
    {
        classes.Add(className);
    }
    public void AddChild(LightNode node)
    {
        children.Add(node);
    }

    public int ChildrenCount()
    {
        return children.Count;
    }

    public override string InnerHTML()
    {
        StringBuilder sb = new StringBuilder();

        foreach (LightNode child in children)
        {
            sb.Append(child.OuterHTML());
        }

        return sb.ToString();
    }

    public override string OuterHTML()
    {
        StringBuilder sb = new StringBuilder();

        string classText = "";

        if (classes.Count > 0)
        {
            classText = $" class=\"{string.Join(" ", classes)}\"";
        }

        if (isSelfClosing)
        {
            sb.Append($"<{tagName}{classText}/>");
        }
        else
        {
            sb.Append($"<{tagName}{classText}>");
            sb.Append(InnerHTML());
            sb.Append($"</{tagName}>");
        }

        return sb.ToString();
    }
}

class Composite
{
    static void Main()
    {
        LightElementNode ul =
            new LightElementNode("ul", "block", false);

        ul.AddClass("menu");

        LightElementNode li1 =
            new LightElementNode("li", "block", false);

        li1.AddChild(new LightTextNode("Home"));

        LightElementNode li2 =
            new LightElementNode("li", "block", false);

        li2.AddChild(new LightTextNode("About"));

        LightElementNode li3 =
            new LightElementNode("li", "block", false);

        li3.AddChild(new LightTextNode("Contacts"));

        ul.AddChild(li1);
        ul.AddChild(li2);
        ul.AddChild(li3);

        Console.WriteLine("OUTER HTML:");
        Console.WriteLine(ul.OuterHTML());

        Console.WriteLine();

        Console.WriteLine("INNER HTML:");
        Console.WriteLine(ul.InnerHTML());

        Console.WriteLine();

        Console.WriteLine("Children count: "
            + ul.ChildrenCount());
    }
}