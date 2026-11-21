using System;

public class Comment
{
    private string _commenterName;
    private string _text;

    public Comment(string commenterName, string Text){
        _commenterName = commenterName;
        _text = Text;
    }

    public string GetDisplayText()
    {
        return $"{_commenterName}: '{_text}' ";
    }
}