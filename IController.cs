// FALL 3:
// VAD: Vi använder ett gränssnitt för att definiera en controller som kan styra en entitet på spelplanen.
// VARFÖR: Detta gör det möjligt att skapa olika typer av controllers som kan styra entiteter på olika sätt,
// utan att behöva ändra på själva spelkoden.
// HUR: IController fungerar genom att den injuceras i både paddle och menu via konstruktorn som IController 
// och paddle anropar GetDirection() på IController-objektet. Den injuceras även i menu via konstruktorn som
// IController[] där det sedan väljs mellan om det ska vara en AIController eller InputController som styr paddeln.

public interface IController
{
    public int GetDirection(ConsoleKey? key);
}