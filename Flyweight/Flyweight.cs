using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

abstract class LightNode
{
    public abstract string OuterHTML();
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
}

class ElementStyle
{
    public string TagName { get; }
    public bool IsBlock { get; }
    public bool IsSelfClosing { get; }

    public ElementStyle(string tagName, bool isBlock, bool isSelfClosing)
    {
        TagName = tagName;
        IsBlock = isBlock;
        IsSelfClosing = isSelfClosing;
    }
}

class ElementFactory
{
    private static Dictionary<string, ElementStyle> styles
        = new Dictionary<string, ElementStyle>();

    public static ElementStyle GetStyle(string tag, bool isBlock, bool selfClosing)
    {
        string key = tag + isBlock + selfClosing;

        if (!styles.ContainsKey(key))
        {
            styles[key] = new ElementStyle(tag, isBlock, selfClosing);
        }

        return styles[key];
    }

    public static int StylesCount()
    {
        return styles.Count;
    }
}

class LightElementNode : LightNode
{
    private ElementStyle style;
    private List<LightNode> children = new List<LightNode>();

    public LightElementNode(ElementStyle style)
    {
        this.style = style;
    }

    public void AddChild(LightNode node)
    {
        children.Add(node);
    }

    public override string OuterHTML()
    {
        StringBuilder sb = new StringBuilder();

        sb.Append("<" + style.TagName + ">");

        foreach (var child in children)
        {
            sb.Append(child.OuterHTML());
        }

        sb.Append("</" + style.TagName + ">");

        return sb.ToString();
    }
}

class Flyweight
{
    static void Main()
    {
        string path = "C:\\Users\\admin\\source\\repos\\KPZ_LAB3\\Flyweight\\book.txt";
        string[] lines = File.ReadAllLines(path);

        List<LightNode> html = new List<LightNode>();

        long before = Process.GetCurrentProcess().PrivateMemorySize64;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].TrimEnd();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            LightElementNode element;

            if (i == 0)
            {
                element = new LightElementNode(
                    ElementFactory.GetStyle("h1", true, false));
            }
            else if (line.Length < 20)
            {
                element = new LightElementNode(
                    ElementFactory.GetStyle("h2", true, false));
            }
            else if (lines[i].StartsWith(" "))
            {
                element = new LightElementNode(
                    ElementFactory.GetStyle("blockquote", true, false));
            }
            else
            {
                element = new LightElementNode(
                    ElementFactory.GetStyle("p", true, false));
            }

            element.AddChild(new LightTextNode(line));
            html.Add(element);
        }

        long after = Process.GetCurrentProcess().PrivateMemorySize64;

        foreach (var node in html)
        {
            Console.WriteLine(node.OuterHTML());
        }

        Console.WriteLine("\nMEMORY INFO");

        Console.WriteLine($"Memory used: {after - before} bytes");
        Console.WriteLine($"Flyweight objects count: {ElementFactory.StylesCount()}");
    }
}