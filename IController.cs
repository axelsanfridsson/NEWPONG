// FALL 3:
// VAD: Vi använder ett gränssnitt för att definiera en controller som kan styra en entitet på spelplanen.
// VARFÖR: Detta gör det möjligt att skapa olika typer av controllers som kan styra entiteter på olika sätt,
// utan att behöva ändra på själva spelkoden.
//

public interface IController
{
    public int GetDirection(ConsoleKey? key);
}