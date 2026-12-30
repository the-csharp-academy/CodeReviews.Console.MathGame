using FindTheAnswer;
using FindTheAnswer.Interfaces;

IOutputUI outputUi = new OutputUI();
IInputUI inputUi = new InputUI();
Game game = new(outputUi, inputUi);
game.Start();
