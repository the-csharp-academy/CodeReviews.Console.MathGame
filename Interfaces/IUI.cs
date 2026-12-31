using System;

namespace FindTheAnswer.Interfaces;

public interface IOutputUI
{
    void Welcome();
    void Level();
    void ShowMessage(string message);
    void SeeList();
}

public interface IInputUI
{
    string GetAnswer();
}