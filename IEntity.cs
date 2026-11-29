// FALL 2:
// VAD: Vi använder ett gränssnitt för att definiera en entitet som kan uppdateras och renderas på spelplanen.
// VARFÖR: Detta gör det möjligt att skapa olika typer av entiteter som kan uppdateras och renderas på olika sätt, 
// utan att behöva ändra på själva spelkoden.
// HUR: IEntity fungerar genom att den injiceras via Game-konstruktorn som IEntity[]
// och run metoden i game anropar update() och render() på IEntity-objekten.

public interface IEntity
{   
    public void Update(ConsoleKey? key);
    public void Render(Table table);
}